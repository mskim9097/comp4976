import { pipeline, env } from "https://cdn.jsdelivr.net/npm/@huggingface/transformers@4";

env.useWasmCache = true;

let generator;

export async function loadModel(onProgress) {
  const adapter = await navigator.gpu?.requestAdapter();
  const device = adapter ? "webgpu" : "wasm";

  generator = await pipeline("text-generation", "onnx-community/Qwen2.5-0.5B-Instruct", {
    dtype: "q4",
    device,
    progress_callback: onProgress,
  });

  return device;
}

// Worked examples shown to the model before the real request: [request, answer, current?].
const EXAMPLES = [
  ["ocean theme", { background: "navy", accent: "sky", shade: "normal", vary: false, reason: "deep sea blue with light water" }],
  ["coffee shop", { background: "mocha", accent: "cream", shade: "normal", vary: false, reason: "coffee brown with cream" }],
  ["something green and calm", { background: "mint", accent: "forest", shade: "lighter", vary: false, reason: "soft calm greens" }],
  ["green and red", { background: "forest", accent: "terracotta", shade: "normal", vary: false, reason: "green page with red buttons" }],
  ["dark background with gold buttons", { background: "charcoal", accent: "mustard", shade: "darker", vary: false, reason: "dark page with gold buttons" }],
  [
    "a theme that fits this person: Weekend hiker who loves misty forests and rainy days.",
    { background: "forest", accent: "mint", shade: "normal", vary: false, reason: "misty forest greens for a hiker" },
  ],
  [
    "cozy cafe with cream cards",
    { background: "chocolate", accent: "mustard", cards: "cream", shade: "normal", vary: false, reason: "warm dark browns with cream cards" },
  ],
  ["halloween", { background: "charcoal", accent: "terracotta", shade: "darker", vary: false, reason: "dark night with pumpkin orange" }],
  ["different shades of brown", { background: "mocha", accent: "sand", shade: "normal", vary: true, reason: "a mix of browns" }],
  [
    "make it warmer",
    { background: "mocha", accent: "sand", shade: "normal", vary: false, reason: "warmer browns instead of cool slate" },
    { background: "slate", cards: null, accent: "sky", shade: "normal", vary: false, reason: "cool blue-grey with light blue" },
  ],
];

// Words that ask to adjust the current look instead of starting fresh.
const ADJUSTING = /\b(warmer|cooler|darker|lighter|calmer|more|less)\b/i;

function requestMessage(request, current) {
  const text = "Request: " + request;
  return current && ADJUSTING.test(request) ? `${text}\nCurrent: ${JSON.stringify(current)}` : text;
}

export async function askForColours(request, colourList, current) {
  const system = `You choose colours for a web page theme. Pick only from these colours:
${colourList.join(", ")}

Reply with ONLY this JSON, no other text:
{"background":"<colour name>","accent":"<colour name>","cards":"<colour name, optional>","shade":"lighter|normal|darker","vary":true|false,"reason":"<short reason>"}

Rules for each field:
- background: the main colour of the page.
- accent: the colour for buttons. It must be a different colour from the background and stand out against it.
- cards: optional. A colour just for the cards. Leave it out to use a shade of the background.
- shade: "lighter" for words like light or pastel, "darker" for words like dark or deep, otherwise "normal".
- vary: true for "different shades" or "mix it up", otherwise false.

Rules for reading the request:
- A named colour maps to the closest colour in the list.
- If two colours are named, the first is the background.
- For themes, places and holidays, use the colours people link with them.
- For a description of a person, use colours that match their interests.
- Cozy means warm dark colours. Calm means soft greens or blues. Bold means strong reds or oranges.`;

  const examples = EXAMPLES.flatMap(([text, answer, before]) => [
    { role: "user", content: requestMessage(text, before) },
    { role: "assistant", content: JSON.stringify(answer) },
  ]);

  const output = await generator(
    [
      { role: "system", content: system },
      ...examples,
      { role: "user", content: requestMessage(request, current) },
    ],
    { do_sample: false, max_new_tokens: 90 },
  );

  return output[0].generated_text.at(-1).content;
}

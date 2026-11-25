using Microsoft.ML;
using StudentGradeML.Models;

// configure paths
string dataPath = Path.Combine(Environment.CurrentDirectory,
        "Data", "student-grades.csv");

string modelPath = Path.Combine(Environment.CurrentDirectory,
        "Output", "StudentGradeModel.zip");

// create the ML context
MLContext mlContext = new MLContext(seed: 1);

// load data
IDataView data = mlContext.Data.LoadFromTextFile<StudentData>(
        dataPath, hasHeader: true, separatorChar: ',');

/*
// build the pipeline
var pipeline = mlContext.Transforms.CopyColumns("Label", nameof(StudentData.FinalGrade))
    .Append(
        mlContext.Transforms.Concatenate(
            "Features",
            nameof(StudentData.Attendance),
            nameof(StudentData.AssignmentAverage),
            nameof(StudentData.Midterm),
            nameof(StudentData.StudyHours)))

    .Append(
        mlContext.Regression.Trainers.FastTree());

// train the model
var model = pipeline.Fit(data);

// save the model
mlContext.Model.Save(model, data.Schema, modelPath);

Console.WriteLine("Model trained.");
*/

var model = mlContext.Model.Load(modelPath, out var modelInputSchema);

// // Let's evaluate the model
// // 1st - split data
// var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

// // 2nd - train the model
// model = pipeline.Fit(split.TrainSet);

// // 3rd - evaluate the model
// var predictions = model.Transform(split.TestSet);
// var metrics = mlContext.Regression.Evaluate(predictions);

// // 4th - print metrics
// Console.WriteLine($"R²: {metrics.RSquared:0.00}");
// Console.WriteLine($"RMSE: {metrics.RootMeanSquaredError:0.00}");

// let's make predictions
// 1st – create sample student
var student = new StudentData
{
    Attendance = 50,
    AssignmentAverage = 60,
    Midterm = 51,
    StudyHours = 2
};

// 2nd – create prediction engine
var predictor = mlContext.Model.CreatePredictionEngine<StudentData, GradePrediction>(model);

// 3rd – make a prediction
var prediction = predictor.Predict(student);

// 4th – display results
Console.WriteLine(
    $"Predicted Final Grade: " +
    $"{prediction.PredictedGrade:0.0}");

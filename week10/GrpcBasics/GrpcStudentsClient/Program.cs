using Grpc.Net.Client;
using GrpcStudentsClient;

// The port number must match the port of the gRPC server.
using var channel = GrpcChannel.ForAddress("http://localhost:5089");

/*
var client = new Greeter.GreeterClient(channel);

var reply = await client.SayHelloAsync(
                  new HelloRequest { Name = "Jane Bond" });
Console.WriteLine("Greeting: " + reply.Message);
Console.WriteLine("Press any key to exit...");
*/

var sClient = new StudentRemote.StudentRemoteClient(channel);

/*
var sInput = new StudentLookupModel { StudentId = 113 };
var sReply = await sClient.GetStudentInfoAsync(sInput);

Console.WriteLine($"ID = {sReply.StudentId}");
Console.WriteLine($"Name = {sReply.FirstName} {sReply.LastName}");
Console.WriteLine($"School = {sReply.School}");
Console.WriteLine($"Gender = {sReply.Gender}");
Console.WriteLine($"Date of Birth = {sReply.DateOfBirth}");
*/

/*
// ########################### Insert Student
StudentModel newStudent = new StudentModel()
{
    FirstName = "Jim",
    LastName = "Cox",
    School = "Multimedia",
    Gender = "Male",
    DateOfBirth = "2000-01-01"
};
var replyNewStudent = sClient.InsertStudent(newStudent);
Console.WriteLine($"Result={replyNewStudent.Result} & isOk={replyNewStudent.IsOk}");
*/

/*
// ########################### Update Student
StudentModel updateStudent = new StudentModel()
{
    StudentId = 113,
    FirstName = "Jane",
    LastName = "Jones",
    School = "Pharmacy",
    Gender = "Female",
    DateOfBirth = "2001-02-02"
};
var replyUpdateStudent = sClient.UpdateStudent(updateStudent);
Console.WriteLine($"Result={replyUpdateStudent.Result} & isOk={replyUpdateStudent.IsOk}");
*/

/*
// ########################### Delete Student
var deleteLookupModel = new StudentLookupModel();
deleteLookupModel.StudentId = 112;
var replyDeleteStudent = sClient.DeleteStudent(deleteLookupModel);
Console.WriteLine($"Result={replyDeleteStudent.Result} & isOk={replyDeleteStudent.IsOk}");
*/

/* */
// ########################### Display all students
var replyAllStudents = sClient.RetrieveAllStudents(new Empty());
foreach (var item in replyAllStudents.Items)
{
    Console.WriteLine($"{item.StudentId} {item.FirstName} {item.LastName} {item.School} {item.Gender} {item.DateOfBirth}");
}


Console.ReadLine();

using System;
using Microsoft.ML.Data;

namespace StudentGradeML.Models;

public class StudentData
{
    [LoadColumn(0)]
    public float Attendance;

    [LoadColumn(1)]
    public float AssignmentAverage;

    [LoadColumn(2)]
    public float Midterm;

    [LoadColumn(3)]
    public float StudyHours;

    [LoadColumn(4)]
    public float FinalGrade;
}


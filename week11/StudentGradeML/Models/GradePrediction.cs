using System;
using Microsoft.ML.Data;

namespace StudentGradeML.Models;

public class GradePrediction
{
    [ColumnName("Score")]
    public float PredictedGrade;
}


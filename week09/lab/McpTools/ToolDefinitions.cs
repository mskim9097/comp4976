public static class McpToolDefinitions
{
    public static class YoungestStudentTool
    {
        public const string Name = "YoungestStudentTool";
        public const string Description = "Returns the youngest student at Hilltop University.";
    }

    public static class CountBySchoolTool
    {
        public const string Name = "CountBySchoolTool";
        public const string Description = "Counts how many students study in a given school (e.g. Medicine) at Hilltop University.";

        public static class Param
        {
            public const string Name = "School";
            public const string Description = "The school name, e.g. Medicine, Nursing, Computing, Business, Mining";
        }
    }

    public static class StudentsByGenderTool
    {
        public const string Name = "StudentsByGenderTool";
        public const string Description = "Lists students of a given gender at Hilltop University.";

        public static class Param
        {
            public const string Name = "Gender";
            public const string Description = "Male or Female";
        }
    }

    public static class StudentsByFirstNameTool
    {
        public const string Name = "StudentsByFirstNameTool";
        public const string Description = "Lists students with a given first name at Hilltop University.";

        public static class Param
        {
            public const string Name = "FirstName";
            public const string Description = "The student's first name, e.g. Ann";
        }
    }

    public static class StudentsByLastNameTool
    {
        public const string Name = "StudentsByLastNameTool";
        public const string Description = "Lists students with a given last name at Hilltop University.";

        public static class Param
        {
            public const string Name = "LastName";
            public const string Description = "The student's last name, e.g. Smith";
        }
    }

    public static class DataTypes
    {
        public const string String = "string";
    }
}

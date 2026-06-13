using System;

namespace Info
{
    public class EnrollmentService
    {
        public EnrollmentRecord ProcessRegistration(Student student, Course course)
        {
            //  Guard Clauses
            if (student is null)
                throw new ArgumentNullException(nameof(student));

            if (course is null)
                throw new ArgumentNullException(nameof(course));

            if (course.EnrolledCount >= course.Capacity)
                throw new InvalidOperationException("Course is full");

            //  Increase enrollment count
            course.EnrolledCount++;

            //  Create record
            return new EnrollmentRecord
            {
                StudentId = student.Id,
                CourseCode = course.Code,
                EnrolledAt = DateTime.UtcNow
            };
        }
    }

    // =========================
    // MODELS
    // =========================

    public class Student
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public int Age { get; set; }
        public decimal GPA { get; set; }
    }

    public class Course
    {
        public required string Code { get; set; }
        public required string Title { get; set; }
        public int Capacity { get; set; }
        public int EnrolledCount { get; set; }
    }

    public class EnrollmentRecord
    {
        public required string StudentId { get; set; }
        public required string CourseCode { get; set; }
        public DateTime EnrolledAt { get; set; }
    }
}
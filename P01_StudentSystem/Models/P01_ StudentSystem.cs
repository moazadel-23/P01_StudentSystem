using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Models
{
    [PrimaryKey(nameof(StudentId))]
    class Student
    {
        public int StudentId { get; set; }
        [MaxLength(100)]
        [Unicode(false)]
        public string? Name { get; set; }
        [MaxLength(10)]
        [Unicode(true)]
        public string? PhoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }
        public List<HomeworkSubmission>? homeworks { get; set; }

    }
    [PrimaryKey(nameof(CourseId))]
    class Course
    {
        public int CourseId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public List<Resource>? resources { get; set; }
        public List<HomeworkSubmission>? Homeworks { get; set; }
    }
    [PrimaryKey(nameof(StudentId), nameof(CourseId))]
    class StudentCourse
    {
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
    }
    enum ResourceType
    {
         Video ,
         Presentation,
         Document,
         Other
    }
    [PrimaryKey(nameof(ResourceId))]
    class Resource
    {
        public int ResourceId { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public ResourceType ResourceType { get; set; }
        public int CourseId { get; set; }
        public Course? course { get; set; }
    }

    enum ContentType
    {
        Application,
        Pdf,
        Zip
    }
    [PrimaryKey(nameof(HomeworkId))]
    class HomeworkSubmission
    {
        public int HomeworkId { get; set; }
        [Unicode(false)]
        public string? Content { get; set; }
        public string? ContentType { get; set; }
        public DateTime SubmissionTime { get; set; }
        public int StudentId { get; set; }
        public Student? student { get; set; }
        public int CourseId { get; set; }
        public Course? course { get; set; }
    }
}

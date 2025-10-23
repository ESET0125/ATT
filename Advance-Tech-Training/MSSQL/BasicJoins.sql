create database LearnJoins;
use LearnJoins;

-- Table to store student details
CREATE TABLE Student (
  StudentId INT IDENTITY(1,1) PRIMARY KEY,
  FirstName VARCHAR(50) NOT NULL,
  LastName VARCHAR(50) NOT NULL,
  DateOfBirth DATE
);


-- Table to store course details
CREATE TABLE Course (
  CourseId INT IDENTITY(1,1) PRIMARY KEY,
  CourseName VARCHAR(100) NOT NULL,
  Credits INT
);

-- Linking table to show which student is enrolled in which course
CREATE TABLE Enrollment (
  EnrollmentId INT IDENTITY(1,1) PRIMARY KEY,
  StudentId INT NOT NULL,
  CourseId INT NOT NULL,
  EnrollmentDate DATE NOT NULL,
  Grade VARCHAR(2) NULL,
  FOREIGN KEY (StudentId) REFERENCES Student(StudentId),
  FOREIGN KEY (CourseId) REFERENCES Course(CourseId)
);

-- Insert 5 students
INSERT INTO Student (FirstName, LastName, DateOfBirth) VALUES
('John', 'Doe', '2000-01-15'),
('Jane', 'Smith', '2001-05-20'),
('Peter', 'Jones', '2000-11-03'),
('Emily', 'Davis', '2002-03-10'),
('Michael', 'Brown', '2001-08-25')
-- Insert 5 courses
INSERT INTO Course (CourseName, Credits) VALUES
('Introduction to SQL', 3),
('Advanced Database Management', 4),
('Web Development Fundamentals', 3),
('Data Structures and Algorithms', 4),
('Computer Networks', 3);

-- Insert enrollment data linking students to courses
INSERT INTO Enrollment (StudentId, CourseId, EnrollmentDate, Grade) VALUES
(1, 1, '2025-09-01', 'A'),
(1, 2, '2025-09-01', 'B'),
(2, 1, '2025-09-01', 'A-'),
(3, 3, '2025-09-05', 'C+'),
(4, 4, '2025-09-05', 'A'),
(5, 5, '2025-09-10', 'B+'),
(5, 1, '2025-09-10', 'C');
select*from Enrollment
select*from Student
select*from Course


select Student.FirstName, Student.LastName, Enrollment.CourseId from Student
inner join Enrollment
on Student.StudentId = Enrollment.CourseId;

-- List all students with the courses they’re enrolled in
select Student.FirstName, Student.LastName, Course.CourseName, Enrollment.EnrollmentDate
from Enrollment
inner join  Student on  Student.StudentId = Enrollment.StudentId
inner join Course on Course.CourseId = Enrollment.CourseId;

-- List all students and their courses (if any)
select Student.FirstName, Student.LastName, Course.CourseName
from Student
left join Enrollment on Student.StudentId = Enrollment.StudentId
left join  Course on Course.CourseId = Enrollment.CourseId

-- List all courses and students enrolled (if any)
select Course.CourseName, Student.FirstName, Student.LastName, Enrollment.EnrollmentDate, Enrollment.Grade
from Course
right join  Enrollment on Course.CourseId = Enrollment.CourseId
right join Student on Student.StudentId = Enrollment.StudentId


CREATE DATABASE StreamSphereDB;
GO

USE StreamSphereDB;
GO

CREATE TABLE Category (
Id INT PRIMARY KEY IDENTITY(1,1),
Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Type(
Id INT PRIMARY KEY IDENTITY(1,1),
Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Library(
Id INT PRIMARY KEY IDENTITY(1,1),
Title NVARCHAR(100) NOT NULL,
ReleaseYear DATE NOT NULL,
CategoryId INT NOT NULL,
	CONSTRAINT FK_Title_Category
	FOREIGN KEY(CategoryId)
	REFERENCES Category(Id),
TypeId INT NOT NULL,
	CONSTRAINT FK_Title_Type
	FOREIGN KEY(TypeId)
	REFERENCES Type(Id)
);
GO

CREATE TABLE Actor(
Id INT PRIMARY KEY IDENTITY(1,1),
FirstName NVARCHAR(100) NOT NULL,
LastName NVARCHAR(100) NOT NULL,
LibraryId INT NOT NULL,
	CONSTRAINT FK_Actor_Library
	FOREIGN KEY(LibraryId)
	REFERENCES Library(Id)
);
GO

CREATE TABLE Series(
Id INT PRIMARY KEY IDENTITY(1,1),
LibraryId INT NOT NULL,
	CONSTRAINT FK_Serie_Library
	FOREIGN KEY(LibraryId)
	REFERENCES Library(Id)
);

CREATE TABLE  Episode(
Id INT PRIMARY KEY IDENTITY(1,1),
EpisodeNumber INT NOT NULL,
SeasonNumber INT NOT NULL,
ReleaseYear DATE NOT NULL,
SerieId INT NOT NULL,
	CONSTRAINT FK_Episode_Series
	FOREIGN KEY(SerieId)
	REFERENCES Series(Id)
);
GO

INSERT INTO Category(Name)
VALUES
('Action'),
('Comedy'),
('Drama');
GO

INSERT INTO Type(Name)
VALUES
('Movie'),
('Series');
GO

INSERT INTO Library(Title, ReleaseYear, CategoryId, TypeId)
VALUES
('The Dark Knight', '2008-07-18', 1, 1),
('Friends', '1994-09-22', 2, 2),
('The Shawshank Redemption', '1994-09-23', 3, 1);
GO

INSERT INTO Actor(FirstName, LastName, LibraryId)
VALUES
('Christian', 'Bale', 1),
('Jennifer', 'Aniston', 2),
('Morgan', 'Freeman', 3);
GO

INSERT INTO Series(LibraryId)
VALUES
(2),
(1),
(3);
GO

INSERT INTO Episode(EpisodeNumber, SeasonNumber, ReleaseYear, SerieId)
VALUES
(1, 1, '1994-09-22', 1),
(2, 1, '1994-09-29', 1),
(3, 1, '1994-10-06', 1);
GO


SELECT * FROM Actor;
SELECT * FROM Category;
SELECT * FROM Episode;
SELECT * FROM Library;
SELECT * FROM Series;
SELECT * FROM Type;
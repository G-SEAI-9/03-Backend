CREATE TABLE Users (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE
);

-- Create (POST)
INSERT INTO
    Users (Name, Email)
VALUES
    ('Hannah', 'hannah@example.org');

-- Read (GET)
SELECT
    *
FROM
    Users;

SELECT
    Name
FROM
    Users
WHERE
    Id = 1;

SELECT
    *
FROM
    Users
ORDER BY
    Name DESC;

-- Update (PUT)
UPDATE Users
SET
    Name = 'Hanna'
WHERE
    Id = 1;

-- Delete (DELETE)
DELETE FROM Users
WHERE
    Id = 1;

CREATE TABLE Posts (
    Id INTEGER PRIMARY KEY,
    Title TEXT NOT NULL,
    UserId INTEGER NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users (Id) ON DELETE CASCADE
);

SELECT
    Posts.Title,
    Users.Name
FROM
    Posts
    JOIN Users ON Posts.UserId = Users.Id;

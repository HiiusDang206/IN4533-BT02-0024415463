INSERT INTO members (full_name, email) VALUES
    ('Nguyễn Tri A', 'a@example.com'),
    ('Trần Văn B', 'b@example.com'),
    ('Lê Minh C', 'c@example.com'),
    ('Bùi Minh D', 'd@example.com');

INSERT INTO courses (title, capacity) VALUES
    ('Lập trình Back End', 30),
    ('Cơ sở dữ liệu',      25),
    ('Thiết kế Web',       20);

INSERT INTO registrations (member_id, course_id, status) VALUES
    (1, 1, 'confirmed'),
    (1, 2, 'pending'),
    (2, 1, 'confirmed'),
    (2, 3, 'cancelled'),
    (3, 2, 'confirmed'),
    (3, 1, 'pending');


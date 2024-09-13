CREATE USER 'read-write-user'@'%' IDENTIFIED BY 'password';
GRANT SELECT, INSERT, UPDATE, DELETE ON cine_magic_database.* TO 'read-write-user'@'%';
FLUSH PRIVILEGES;

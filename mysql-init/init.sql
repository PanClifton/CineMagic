CREATE USER 'read-write-user'@'%' IDENTIFIED BY 'password';
GRANT ALL PRIVILEGES ON cine_magic_database.* TO 'read-write-user'@'%';
FLUSH PRIVILEGES;

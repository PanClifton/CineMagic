CREATE USER 'cine_user'@'%' IDENTIFIED BY 'user_password';
GRANT ALL PRIVILEGES ON cine_magic_database.* TO 'cine_user'@'%';
FLUSH PRIVILEGES;

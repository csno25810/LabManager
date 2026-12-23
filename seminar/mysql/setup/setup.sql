CREATE DATABASE IF NOT EXISTS listmemo CHARACTER SET utf8mb4;

CREATE USER IF NOT EXISTS 'listmemo'@'127.0.0.1' IDENTIFIED BY 'listmemo';
ALTER USER 'listmemo'@'127.0.0.1' IDENTIFIED BY 'listmemo';
GRANT ALL PRIVILEGES ON listmemo.* TO 'listmemo'@'127.0.0.1';

CREATE USER IF NOT EXISTS 'listmemo'@'localhost' IDENTIFIED BY 'listmemo';
ALTER USER 'listmemo'@'localhost' IDENTIFIED BY 'listmemo';
GRANT ALL PRIVILEGES ON listmemo.* TO 'listmemo'@'localhost';

FLUSH PRIVILEGES;

USE listmemo;

CREATE TABLE IF NOT EXISTS memo (
  id INT NOT NULL AUTO_INCREMENT,
  body VARCHAR(100) NOT NULL,
  PRIMARY KEY (id)
);

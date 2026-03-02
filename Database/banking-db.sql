CREATE DATABASE banking_db;
USE banking_db;
SHOW DATABASES;

CREATE TABLE users (
	id INT AUTO_INCREMENT PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role ENUM('admin' , 'customer') DEFAULT 'customer',
    is_active TINYINT(1) DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
-- Insert test data
INSERT INTO users (full_name, email, password_hash, role)
VALUES ('Test Admin', 'admin@bank.com', '123456', 'admin');
USE banking_db;

-- Add missing column
ALTER TABLE users 
ADD COLUMN created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP;

-- Verify
DESCRIBE users;
-- Check data
SELECT * FROM users;

-- Add Account Table to MySQL

USE banking_db;

CREATE TABLE accounts (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    account_number VARCHAR(20) NOT NULL UNIQUE,
    balance DECIMAL(15,2) DEFAULT 0.00,
    account_type ENUM('saving','current') DEFAULT 'saving',
    status ENUM('active','inactive') DEFAULT 'active',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id)
);

-- Verify
DESCRIBE accounts;

--  — Add Transactions Table to MySQL
USE banking_db;

CREATE TABLE transactions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    from_account VARCHAR(20),
    to_account VARCHAR(20),
    amount DECIMAL(15,2) NOT NULL,
    type ENUM('transfer','deposit','withdraw') NOT NULL,
    status ENUM('success','failed','pending') DEFAULT 'pending',
    note VARCHAR(255),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Verify
DESCRIBE transactions;
-- Chess ATM Database Setup
CREATE DATABASE IF NOT EXISTS chess_atm;
USE chess_atm;

-- Users / Cards table
CREATE TABLE IF NOT EXISTS accounts (
    id INT AUTO_INCREMENT PRIMARY KEY,
    card_number VARCHAR(16) NOT NULL UNIQUE,
    pin VARCHAR(255) NOT NULL,
    holder_name VARCHAR(100) NOT NULL,
    checking_balance DECIMAL(10,2) NOT NULL DEFAULT 1000.00,
    savings_balance DECIMAL(10,2) NOT NULL DEFAULT 5000.00,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Transaction history
CREATE TABLE IF NOT EXISTS transactions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    account_id INT NOT NULL,
    transaction_type ENUM('WITHDRAW', 'DEPOSIT', 'TRANSFER_TO_SAVINGS', 'TRANSFER_TO_CHECKING') NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    account_source ENUM('CHECKING', 'SAVINGS') NOT NULL,
    description VARCHAR(255),
    balance_after_checking DECIMAL(10,2) NOT NULL,
    balance_after_savings DECIMAL(10,2) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (account_id) REFERENCES accounts(id)
);

-- Insert default account (PIN: 2013)
-- PIN is stored as SHA2 hash
INSERT INTO accounts (card_number, pin, holder_name, checking_balance, savings_balance)
VALUES ('4532015112830366', SHA2('2013', 256), 'Magnus Carlsen', 2500.00, 10000.00)
ON DUPLICATE KEY UPDATE id=id;

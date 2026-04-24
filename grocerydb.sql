-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Apr 24, 2026 at 04:57 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `grocerydb`
--

-- --------------------------------------------------------

--
-- Table structure for table `categoryt`
--

CREATE TABLE `categoryt` (
  `CategoryId` int(11) NOT NULL,
  `CategoryName` longtext NOT NULL,
  `CategoryDescription` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `categoryt`
--

INSERT INTO `categoryt` (`CategoryId`, `CategoryName`, `CategoryDescription`) VALUES
(1, 'Food', 'Pizza, Tacos, etc.'),
(2, 'Beverages', 'Soda, Alcohol, etc.'),
(3, 'Snacks', 'Chips, Chocolates, and Candies');

-- --------------------------------------------------------

--
-- Table structure for table `groceryitemt`
--

CREATE TABLE `groceryitemt` (
  `ProductId` int(11) NOT NULL,
  `CategoryId` int(11) NOT NULL,
  `ProdName` longtext NOT NULL,
  `Price` double NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `groceryitemt`
--

INSERT INTO `groceryitemt` (`ProductId`, `CategoryId`, `ProdName`, `Price`) VALUES
(1, 1, 'Pizza', 2.4),
(2, 2, 'Red Horse', 2.3),
(3, 3, 'Nova', 1.2),
(4, 3, 'Piattos', 1.2);

-- --------------------------------------------------------

--
-- Table structure for table `userst`
--

CREATE TABLE `userst` (
  `UserId` int(11) NOT NULL,
  `CategoryId` int(11) NOT NULL,
  `FirstName` longtext NOT NULL,
  `LastName` longtext NOT NULL,
  `Address` longtext NOT NULL,
  `UserName` longtext NOT NULL,
  `Password` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `userst`
--

INSERT INTO `userst` (`UserId`, `CategoryId`, `FirstName`, `LastName`, `Address`, `UserName`, `Password`) VALUES
(1, 1, 'Lebron', 'James', 'Zone VI6, Bayambang, Pangasinan', 'dagoat', 'password123');

-- --------------------------------------------------------

--
-- Table structure for table `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `__efmigrationshistory`
--

INSERT INTO `__efmigrationshistory` (`MigrationId`, `ProductVersion`) VALUES
('20260424070104_InitialCreate', '9.0.15'),
('20260424074645_RenameTable', '9.0.15'),
('20260424075355_InitialCreate2', '9.0.15'),
('20260424134718_UpdateQuantityToDouble', '9.0.15');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `categoryt`
--
ALTER TABLE `categoryt`
  ADD PRIMARY KEY (`CategoryId`);

--
-- Indexes for table `groceryitemt`
--
ALTER TABLE `groceryitemt`
  ADD PRIMARY KEY (`ProductId`),
  ADD KEY `IX_GroceryItemT_CategoryId` (`CategoryId`);

--
-- Indexes for table `userst`
--
ALTER TABLE `userst`
  ADD PRIMARY KEY (`UserId`);

--
-- Indexes for table `__efmigrationshistory`
--
ALTER TABLE `__efmigrationshistory`
  ADD PRIMARY KEY (`MigrationId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `categoryt`
--
ALTER TABLE `categoryt`
  MODIFY `CategoryId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `groceryitemt`
--
ALTER TABLE `groceryitemt`
  MODIFY `ProductId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `userst`
--
ALTER TABLE `userst`
  MODIFY `UserId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `groceryitemt`
--
ALTER TABLE `groceryitemt`
  ADD CONSTRAINT `FK_GroceryItemT_CategoryT_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `categoryt` (`CategoryId`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

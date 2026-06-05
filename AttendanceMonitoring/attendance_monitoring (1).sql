-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Apr 27, 2026 at 10:16 AM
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
-- Database: `attendance_monitoring`
--

-- --------------------------------------------------------

--
-- Table structure for table `admin_table`
--

CREATE TABLE `admin_table` (
  `ADMIN_ID` int(11) NOT NULL,
  `USERNAME` varchar(255) NOT NULL,
  `PASSWORD` varchar(255) NOT NULL,
  `POSITION` varchar(255) NOT NULL,
  `STATUS` varchar(50) NOT NULL DEFAULT 'Active'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `admin_table`
--

INSERT INTO `admin_table` (`ADMIN_ID`, `USERNAME`, `PASSWORD`, `POSITION`, `STATUS`) VALUES
(1, 'admin', '12345', 'Principal', 'Active'),
(2, 'jdelacruz', 'bd94dcda26fccb4e68d6a31f9b5aac0b571ae266d822620e901ef7ebe3a11d4f', 'Registrar', 'Active'),
(3, 'mreyes', 'e8fa823a76f3aaf7068fd2068ba81d1fcb3b680bd854276ddc42d6139754240b', 'Guidance Counselor', 'Active');

-- --------------------------------------------------------

--
-- Table structure for table `announcement_table`
--

CREATE TABLE `announcement_table` (
  `ANNOUNCEMENT_ID` int(11) NOT NULL,
  `TITLE` text NOT NULL,
  `DESCRIPTION` text NOT NULL,
  `ANNOUNCEMENT_DATE` datetime NOT NULL DEFAULT current_timestamp(),
  `STATUS` varchar(55) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `announcement_table`
--

INSERT INTO `announcement_table` (`ANNOUNCEMENT_ID`, `TITLE`, `DESCRIPTION`, `ANNOUNCEMENT_DATE`, `STATUS`) VALUES
(1, 'Welcome Back!', 'Classes resume on January 6, 2026. Please be on time.', '2026-01-05 07:00:00', 'Active'),
(2, 'Semestral Examination', 'First semester exams will be held on February 10-14, 2026.', '2026-01-20 08:00:00', 'Active'),
(3, 'Attendance Reminder', 'Students with 3 or more absences will be referred to the guidance office.', '2026-02-01 09:00:00', 'Active');

-- --------------------------------------------------------

--
-- Table structure for table `attendance_table`
--

CREATE TABLE `attendance_table` (
  `ATTENDANCE_ID` int(11) NOT NULL,
  `LRN` varchar(12) NOT NULL,
  `TIME_IN` time NOT NULL,
  `TIME_OUT` time DEFAULT NULL,
  `ATTENDANCE_DATE` date NOT NULL,
  `STATUS` int(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `logs_table`
--

CREATE TABLE `logs_table` (
  `LOGS_ID` int(11) NOT NULL,
  `LEVEL/STRAND` varchar(255) NOT NULL,
  `STUDENT_COUNT` int(11) NOT NULL DEFAULT 0,
  `LOG_DATE` date NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `settings_table`
--

CREATE TABLE `settings_table` (
  `SETTING_ID` int(11) NOT NULL,
  `SETTING_KEY` varchar(100) NOT NULL,
  `FILE_PATH` varchar(500) NOT NULL,
  `UPDATED_AT` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `settings_table`
--

INSERT INTO `settings_table` (`SETTING_ID`, `SETTING_KEY`, `FILE_PATH`, `UPDATED_AT`) VALUES
(1, 'attendance_mode', 'AUTO', '2026-04-27 12:58:58'),
(2, 'student_picfolder', 'C:\\Users\\User\\Downloads\\attendance_monitoring (2) 1\\attendance_monitoring (4)\\attendance_monitoring\\student_pictures', '2026-04-13 13:37:50'),
(3, 'sms_mode', 'TIMEINOUT', '2026-04-27 16:12:03');

-- --------------------------------------------------------

--
-- Table structure for table `sms_table`
--

CREATE TABLE `sms_table` (
  `SMS_ID` int(11) NOT NULL,
  `LRN` varchar(12) NOT NULL,
  `MESSAGE` text NOT NULL,
  `DATE` date NOT NULL,
  `TIME` time NOT NULL,
  `STATUS` varchar(50) NOT NULL DEFAULT 'Pending'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sms_table`
--

INSERT INTO `sms_table` (`SMS_ID`, `LRN`, `MESSAGE`, `DATE`, `TIME`, `STATUS`) VALUES
(1, '393242823492', 'Your child Juan dela Cruz has timed IN at 07:15 AM on 03/02/2026.', '2026-03-02', '07:15:00', 'Sent'),
(2, '138429388020', 'Your child Maria Santos has timed IN at 07:20 AM on 03/02/2026.', '2026-03-02', '07:20:00', 'Sent'),
(3, '137245959776', 'Your child Carlos Mendoza has timed IN at 07:25 AM on 03/02/2026.', '2026-03-02', '07:25:00', 'Sent'),
(4, '393242823492', 'Your child Juan dela Cruz has timed OUT at 05:00 PM on 03/02/2026.', '2026-03-02', '17:00:00', 'Sent'),
(5, '193840402932', 'Your child Sofia Villanueva has timed IN at 07:05 AM on 03/03/2026.', '2026-03-03', '07:05:00', 'Sent'),
(6, '402608150113', 'Your child Miguel Torres has timed IN at 07:45 AM on 03/03/2026.', '2026-03-03', '07:45:00', 'Pending');

-- --------------------------------------------------------

--
-- Table structure for table `student_table`
--

CREATE TABLE `student_table` (
  `STUDENT_ID` int(11) NOT NULL,
  `LRN` varchar(12) NOT NULL,
  `STUDENT_NAME` varchar(255) NOT NULL,
  `YEAR_LEVEL` int(11) NOT NULL,
  `STRAND` varchar(255) DEFAULT NULL,
  `SCHOOL_YEAR` varchar(20) NOT NULL,
  `ADDRESS` varchar(255) NOT NULL,
  `GENDER` varchar(50) NOT NULL,
  `GUARDIAN_NAME` varchar(255) NOT NULL,
  `GUARDIAN_NUMBER` varchar(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `student_table`
--

INSERT INTO `student_table` (`STUDENT_ID`, `LRN`, `STUDENT_NAME`, `YEAR_LEVEL`, `STRAND`, `SCHOOL_YEAR`, `ADDRESS`, `GENDER`, `GUARDIAN_NAME`, `GUARDIAN_NUMBER`) VALUES
(1, '393242823492', 'Maximiliano Alessandro Ferdinandus Christopher Jonathan Montgomery Wellington Rutherford III', 11, 'STEM', '2025-2026', '123 Rizal St., Manila', 'Male', 'Maria dela Cruz', '9489997622'),
(2, '138429388020', 'Maria Santos', 11, 'STEM', '2025-2026', '456 Bonifacio Ave., Manila', 'Female', 'Pedro Santos', '9489997622'),
(3, '403586438011', 'Jose Reyes', 12, 'ABM', '2025-2026', '789 Mabini Blvd., Quezon City', 'Male', 'Ana Reyes', '9489997622'),
(4, '342850390531', 'Ana Gomez', 12, 'ABM', '2025-2026', '321 Luna St., Pasay', 'Female', 'Luis Gomez', '9489997622'),
(5, '137245959776', 'Carlos Mendoza', 11, 'HUMSS', '2025-2026', '654 Aguinaldo Rd., Makati', 'Male', 'Rosa Mendoza', '9489997622'),
(6, '193840402932', 'Sofia Villanueva', 11, 'TVL-ICT', '2025-2026', '987 Quezon Ave., Caloocan', 'Female', 'Ramon Villanueva', '9489997622'),
(7, '402608150113', 'Miguel Torres', 12, 'TVL-ICT', '2025-2026', '147 Shaw Blvd., Mandaluyong', 'Male', 'Elena Torres', '9489997622'),
(8, '419234021398', 'Isabella Flores', 12, 'TVL-HE', '2025-2026', '258 EDSA, Pasig', 'Female', 'Dante Flores', '9489997622'),
(9, '482193847561', 'Liam Cruz', 3, NULL, '2025-2026', 'Manila', 'Male', 'Rosa Cruz', '9489997622'),
(10, '593847120394', 'Sophia Reyes', 6, NULL, '2025-2026', 'Quezon City', 'Female', 'Mario Reyes', '9489997622'),
(11, '120394857612', 'Ethan Santos', 8, NULL, '2025-2026', 'Makati', 'Male', 'Liza Santos', '9489997622'),
(12, '938475612309', 'Mia Garcia', 10, NULL, '2025-2026', 'Pasig', 'Female', 'Pedro Garcia', '9489997622'),
(13, '847561203948', 'Noah Mendoza', 2, NULL, '2025-2026', 'Taguig', 'Male', 'Ana Mendoza', '9489997622'),
(14, '293847561209', 'Ava Bautista', 5, NULL, '2025-2026', 'Caloocan', 'Female', 'Juan Bautista', '9489997622'),
(15, '384756120948', 'Lucas Ramos', 7, NULL, '2025-2026', 'Manila', 'Male', 'Carla Ramos', '9489997622'),
(16, '564738291045', 'Isabella Torres', 9, NULL, '2025-2026', 'Pasay', 'Female', 'Diego Torres', '9489997622'),
(17, '918273645019', 'James Flores', 4, NULL, '2025-2026', 'Mandaluyong', 'Male', 'Maria Flores', '9489997622'),
(18, '374829105672', 'Emily Navarro', 1, NULL, '2025-2026', 'Marikina', 'Female', 'Jose Navarro', '9489997622'),
(19, '102938475610', 'Daniel Villanueva', 11, 'STEM', '2025-2026', 'Quezon City', 'Male', 'Ramon Villanueva', '9489997622'),
(20, '293847561092', 'Chloe Aquino', 12, 'ABM', '2025-2026', 'Manila', 'Female', 'Luis Aquino', '9489997622'),
(21, '384756120983', 'Matthew Castro', 11, 'HUMMS', '2025-2026', 'Pasig', 'Male', 'Elena Castro', '9489997622'),
(22, '918273645098', 'Olivia Diaz', 12, 'GAS', '2025-2026', 'Makati', 'Female', 'Marco Diaz', '9489997622'),
(23, '564738291023', 'Jacob Rivera', 11, 'TVL-ICT', '2025-2026', 'Taguig', 'Male', 'Nina Rivera', '9489997622'),
(24, '847561203901', 'Hannah Lopez', 12, 'TVL-HE', '2025-2026', 'Pasay', 'Female', 'Carlo Lopez', '9489997622'),
(25, '374829105612', 'Joshua Gomez', 11, 'TVL-IA', '2025-2026', 'Caloocan', 'Male', 'Rosa Gomez', '9506505896'),
(26, '918273645011', 'Grace Perez', 12, 'STEM', '2025-2026', 'Marikina', 'Female', 'Pablo Perez', '9178917777'),
(27, '293847561078', 'Andrew Ramos', 11, 'ABM', '2025-2026', 'Manila', 'Male', 'Liza Ramos', '9189028888'),
(28, '384756120977', 'Sofia Santos', 12, 'HUMMS', '2025-2026', 'Quezon City', 'Female', 'Pedro Santos', '9190139999'),
(29, '102938475611', 'Caleb Cruz', 7, NULL, '2025-2026', 'Taguig', 'Male', 'Rosa Cruz', '9171110001'),
(30, '102938475612', 'Ella Garcia', 8, NULL, '2025-2026', 'Makati', 'Female', 'Juan Garcia', '9182220002'),
(31, '102938475613', 'Nathan Reyes', 9, NULL, '2025-2026', 'Pasig', 'Male', 'Maria Reyes', '9193330003'),
(32, '102938475614', 'Lily Mendoza', 10, NULL, '2025-2026', 'Manila', 'Female', 'Jose Mendoza', '9174440004'),
(33, '102938475615', 'Ryan Bautista', 5, NULL, '2025-2026', 'Quezon City', 'Male', 'Carla Bautista', '9185550005'),
(34, '102938475616', 'Zoe Ramos', 6, NULL, '2025-2026', 'Pasay', 'Female', 'Diego Ramos', '9196660006'),
(35, '102938475617', 'Dylan Torres', 3, NULL, '2025-2026', 'Caloocan', 'Male', 'Elena Torres', '9177770007'),
(36, '102938475618', 'Aria Flores', 4, NULL, '2025-2026', 'Marikina', 'Female', 'Marco Flores', '9188880008'),
(37, '102938475619', 'Sebastian Navarro', 2, NULL, '2025-2026', 'Mandaluyong', 'Male', 'Ana Navarro', '9199990009'),
(38, '102938475620', 'Harper Diaz', 1, NULL, '2025-2026', 'Taguig', 'Female', 'Luis Diaz', '9170000010'),
(39, '102938475621', 'Aaron Cruz', 11, 'GAS', '2025-2026', 'Manila', 'Male', 'Rosa Cruz', '9171000011'),
(40, '102938475622', 'Bianca Reyes', 12, 'TVL-ICT', '2025-2026', 'Quezon City', 'Female', 'Mario Reyes', '9182000012'),
(41, '102938475623', 'Carlos Santos', 11, 'TVL-HE', '2025-2026', 'Makati', 'Male', 'Liza Santos', '9193000013'),
(42, '102938475624', 'Diana Garcia', 12, 'TVL-IA', '2025-2026', 'Pasig', 'Female', 'Pedro Garcia', '9174000014'),
(43, '102938475625', 'Edward Mendoza', 11, 'STEM', '2025-2026', 'Taguig', 'Male', 'Ana Mendoza', '9165000015'),
(44, '102938475626', 'Faith Bautista', 12, 'ABM', '2025-2026', 'Caloocan', 'Female', 'Juan Bautista', '9156000016'),
(45, '102938475627', 'George Ramos', 11, 'HUMMS', '2025-2026', 'Manila', 'Male', 'Carla Ramos', '9177000017'),
(46, '102938475628', 'Hazel Torres', 12, 'GAS', '2025-2026', 'Pasay', 'Female', 'Diego Torres', '9188000018'),
(47, '102938475629', 'Ivan Flores', 11, 'TVL-ICT', '2025-2026', 'Mandaluyong', 'Male', 'Maria Flores', '9199000019'),
(48, '102938475630', 'Jasmine Navarro', 12, 'TVL-HE', '2025-2026', 'Marikina', 'Female', 'Jose Navarro', '9160000020'),
(49, '102938475631', 'Kevin Diaz', 4, NULL, '2025-2026', 'Taguig', 'Male', 'Luis Diaz', '9171110021'),
(50, '102938475632', 'Lara Cruz', 6, NULL, '2025-2026', 'Manila', 'Female', 'Rosa Cruz', '9182220022'),
(51, '102938475633', 'Mark Reyes', 8, NULL, '2025-2026', 'Quezon City', 'Male', 'Mario Reyes', '9193330023'),
(52, '102938475634', 'Nina Santos', 10, NULL, '2025-2026', 'Makati', 'Female', 'Liza Santos', '9174440024'),
(53, '102938475635', 'Oscar Garcia', 9, NULL, '2025-2026', 'Pasig', 'Male', 'Pedro Garcia', '9185550025'),
(54, '102938475636', 'Paula Mendoza', 7, NULL, '2025-2026', 'Taguig', 'Female', 'Ana Mendoza', '9196660026'),
(55, '102938475637', 'Quinn Bautista', 5, NULL, '2025-2026', 'Caloocan', 'Male', 'Juan Bautista', '9177770027'),
(56, '102938475638', 'Rina Ramos', 3, NULL, '2025-2026', 'Manila', 'Female', 'Carla Ramos', '9188880028'),
(57, '102938475639', 'Sam Torres', 2, NULL, '2025-2026', 'Pasay', 'Male', 'Diego Torres', '9199990029'),
(58, '102938475640', 'Tina Flores', 1, NULL, '2025-2026', 'Mandaluyong', 'Female', 'Maria Flores', '9160000030'),
(59, '233223322', 'Fritz Baider', 11, 'ABM', '2025 - 2026', 'afasdfbfab', 'MALE', 'ALMA', 'wefsdasffsd');

-- --------------------------------------------------------

--
-- Table structure for table `subscription_table`
--

CREATE TABLE `subscription_table` (
  `SUBSCRIPTION_ID` int(11) NOT NULL,
  `LRN` varchar(12) NOT NULL,
  `SUBSCRIPTION_PLAN` varchar(255) NOT NULL,
  `SUBSCRIPTION_START` date DEFAULT NULL,
  `SUBSCRIPTION_EXPIRY` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `subscription_table`
--

INSERT INTO `subscription_table` (`SUBSCRIPTION_ID`, `LRN`, `SUBSCRIPTION_PLAN`, `SUBSCRIPTION_START`, `SUBSCRIPTION_EXPIRY`) VALUES
(1, '393242823492', '10 MONTHS', '2026-03-01', '2027-01-01'),
(2, '403586438011', '1 MONTH', '2026-03-01', '2026-04-01'),
(3, '138429388020', '1 MONTH', '2026-03-01', '2026-04-01'),
(4, '137245959776', '1 MONTH', '2026-03-01', '2026-04-01'),
(5, '342850390531', '1 MONTH', '2026-03-01', '2026-04-01'),
(6, '918273645019', '1 MONTH', '2026-03-01', '2026-04-01'),
(7, '374829105612', '1 MONTH', '2026-03-01', '0000-00-00'),
(8, '374829105672', '1 MONTH', '2026-03-01', NULL),
(9, '384756120983', '1 MONTH', '2026-03-01', '2026-04-01'),
(10, '564738291023', '1 MONTH', '2026-03-01', NULL),
(11, '564738291045', '1 MONTH', '2026-03-01', '2026-04-01'),
(12, '384756120948', '1 MONTH', '2026-03-01', '2026-04-01'),
(13, '918273645098', '1 MONTH', '2026-03-01', '2026-04-01'),
(14, '402608150113', '1 MONTH', '2026-03-01', '2026-04-01'),
(15, '193840402932', '1 MONTH', '2026-03-01', NULL),
(16, '120394857612', '1 MONTH', '2026-03-01', '2026-04-01'),
(17, '938475612309', '1 MONTH', '2026-03-01', '2026-04-01'),
(18, '482193847561', '1 MONTH', '2026-03-01', '2026-04-01'),
(19, '293847561209', '1 MONTH', '2026-03-01', '2026-04-01'),
(20, '847561203948', '1 MONTH', '2026-03-01', '2026-04-01'),
(21, '593847120394', '1 MONTH', '2026-03-01', '2026-04-01'),
(22, '419234021398', '1 MONTH', '2026-03-01', '2026-04-01'),
(23, '102938475610', '1 MONTH', '2026-03-01', '2026-04-01'),
(24, '847561203901', '1 MONTH', '2026-03-01', '2026-04-01'),
(28, '847561203901', '', '2026-04-13', '2026-04-13'),
(29, '564738291023', '3 MONTHS', '2026-04-13', '2026-07-13'),
(30, '918273645098', '10 MONTHS', '2026-04-13', '2027-02-13'),
(31, '384756120983', '1 MONTH', '2026-04-13', '2026-05-13');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `admin_table`
--
ALTER TABLE `admin_table`
  ADD PRIMARY KEY (`ADMIN_ID`);

--
-- Indexes for table `announcement_table`
--
ALTER TABLE `announcement_table`
  ADD PRIMARY KEY (`ANNOUNCEMENT_ID`);

--
-- Indexes for table `attendance_table`
--
ALTER TABLE `attendance_table`
  ADD PRIMARY KEY (`ATTENDANCE_ID`),
  ADD UNIQUE KEY `uq_att_lrn_date` (`LRN`,`ATTENDANCE_DATE`);

--
-- Indexes for table `logs_table`
--
ALTER TABLE `logs_table`
  ADD PRIMARY KEY (`LOGS_ID`);

--
-- Indexes for table `settings_table`
--
ALTER TABLE `settings_table`
  ADD PRIMARY KEY (`SETTING_ID`),
  ADD UNIQUE KEY `uq_setting_key` (`SETTING_KEY`);

--
-- Indexes for table `sms_table`
--
ALTER TABLE `sms_table`
  ADD PRIMARY KEY (`SMS_ID`),
  ADD KEY `fk_sms_student` (`LRN`);

--
-- Indexes for table `student_table`
--
ALTER TABLE `student_table`
  ADD PRIMARY KEY (`STUDENT_ID`),
  ADD UNIQUE KEY `LRN` (`LRN`);

--
-- Indexes for table `subscription_table`
--
ALTER TABLE `subscription_table`
  ADD PRIMARY KEY (`SUBSCRIPTION_ID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `admin_table`
--
ALTER TABLE `admin_table`
  MODIFY `ADMIN_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `announcement_table`
--
ALTER TABLE `announcement_table`
  MODIFY `ANNOUNCEMENT_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `attendance_table`
--
ALTER TABLE `attendance_table`
  MODIFY `ATTENDANCE_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=143;

--
-- AUTO_INCREMENT for table `settings_table`
--
ALTER TABLE `settings_table`
  MODIFY `SETTING_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `sms_table`
--
ALTER TABLE `sms_table`
  MODIFY `SMS_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `student_table`
--
ALTER TABLE `student_table`
  MODIFY `STUDENT_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=66;

--
-- AUTO_INCREMENT for table `subscription_table`
--
ALTER TABLE `subscription_table`
  MODIFY `SUBSCRIPTION_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=32;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

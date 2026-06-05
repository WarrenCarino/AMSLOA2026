-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 20, 2026 at 11:50 AM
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
(1, 'admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Principal', 'Active'),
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
(3, 'Attendance Reminder', 'Students with 3 or more absences will be referred to the guidance office.', '2026-02-01 09:00:00', 'Inactive'),
(4, 'Class Advisory', 'No Classes Today!', '2026-04-30 00:00:00', 'Inactive');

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

--
-- Dumping data for table `attendance_table`
--

INSERT INTO `attendance_table` (`ATTENDANCE_ID`, `LRN`, `TIME_IN`, `TIME_OUT`, `ATTENDANCE_DATE`, `STATUS`) VALUES
(169, '393242823492', '17:31:06', NULL, '2026-04-27', 0),
(170, '293847561092', '08:58:14', NULL, '2026-04-28', 0),
(171, '384756120983', '08:58:17', NULL, '2026-04-28', 0),
(172, '593847120394', '08:58:20', NULL, '2026-04-28', 0),
(173, '938475612309', '08:58:30', NULL, '2026-04-28', 0),
(174, '293847561209', '08:59:10', NULL, '2026-04-28', 0),
(175, '918273645019', '08:59:15', NULL, '2026-04-28', 0),
(176, '847561203948', '08:59:18', NULL, '2026-04-28', 0),
(177, '918273645098', '08:59:21', NULL, '2026-04-28', 0),
(178, '193840402932', '08:59:24', NULL, '2026-04-28', 0),
(179, '482193847561', '08:59:27', NULL, '2026-04-28', 0),
(180, '419234021398', '08:59:30', '16:18:53', '2026-04-29', 0),
(181, '120394857612', '08:59:34', '16:18:47', '2026-04-29', 0),
(182, '374829105612', '08:59:38', '16:18:39', '2026-04-29', 0),
(183, '564738291023', '08:59:43', NULL, '2026-04-28', 0),
(184, '847561203901', '08:59:47', NULL, '2026-04-28', 0),
(186, '384756120948', '08:59:54', '16:27:18', '2026-04-28', 0),
(187, '137245959776', '08:59:59', NULL, '2026-04-28', 0),
(188, '402608150113', '09:00:03', '16:26:43', '2026-04-28', 0),
(189, '138429388020', '09:00:05', NULL, '2026-04-28', 0),
(192, '293847561092', '16:16:00', NULL, '2026-04-29', 0),
(193, '384756120948', '16:16:11', NULL, '2026-04-29', 0),
(194, '138429388020', '16:16:28', NULL, '2026-04-30', 0),
(195, '393242823492', '16:16:41', '18:11:34', '2026-04-30', 0),
(196, '402608150113', '16:17:01', '18:11:30', '2026-04-30', 0),
(197, '847561203901', '16:18:22', NULL, '2026-04-30', 1),
(198, '564738291023', '16:18:33', NULL, '2026-04-29', 1),
(199, '374829105672', '18:11:20', NULL, '2026-04-30', 0),
(200, '918273645098', '13:36:00', NULL, '2026-05-02', 0),
(201, '938475612309', '13:36:04', NULL, '2026-05-02', 0),
(202, '847561203948', '13:36:13', NULL, '2026-05-02', 0),
(203, '918273645019', '13:36:20', NULL, '2026-05-02', 0),
(204, '293847561209', '13:36:30', NULL, '2026-05-02', 0),
(205, '593847120394', '13:36:38', NULL, '2026-05-02', 0),
(206, '137245959776', '13:36:52', NULL, '2026-05-02', 0),
(207, '293847561092', '13:37:02', NULL, '2026-05-02', 0),
(208, '120394857612', '13:37:10', NULL, '2026-05-02', 0),
(209, '384756120948', '13:39:00', NULL, '2026-05-02', 0),
(210, '374829105672', '13:39:07', NULL, '2026-05-02', 0),
(211, '482193847561', '13:39:12', NULL, '2026-05-02', 0),
(212, '193840402932', '13:39:17', NULL, '2026-05-02', 0),
(213, '419234021398', '13:39:23', NULL, '2026-05-02', 0),
(214, '374829105612', '13:39:42', NULL, '2026-05-02', 0),
(215, '138429388020', '13:39:49', NULL, '2026-05-04', 0),
(216, '564738291023', '13:39:58', NULL, '2026-05-02', 0),
(217, '847561203901', '13:40:09', NULL, '2026-05-02', 0),
(218, '393242823492', '13:40:16', NULL, '2026-05-02', 0),
(278, '138429388020', '15:40:45', NULL, '2026-05-08', 1),
(279, '137245959776', '15:40:48', NULL, '2026-05-08', 1),
(280, '393242823492', '15:40:51', NULL, '2026-05-08', 1),
(281, '293847561092', '15:40:58', NULL, '2026-05-08', 0),
(282, '384756120983', '15:41:02', NULL, '2026-05-08', 0),
(283, '593847120394', '15:41:13', NULL, '2026-05-08', 1),
(284, '293847561209', '15:41:21', NULL, '2026-05-08', 1),
(285, '918273645019', '15:41:27', NULL, '2026-05-08', 1),
(286, '384756120948', '15:47:13', NULL, '2026-05-08', 1),
(311, '847561203901', '11:14:26', NULL, '2026-05-09', 1),
(312, '564738291045', '11:14:29', NULL, '2026-05-09', 1),
(313, '193840402932', '11:14:31', NULL, '2026-05-09', 1),
(314, '938475612309', '11:14:34', NULL, '2026-05-09', 1),
(315, '293847561092', '11:14:36', NULL, '2026-05-09', 0),
(316, '293847561209', '11:14:38', NULL, '2026-05-09', 1),
(317, '593847120394', '11:14:40', NULL, '2026-05-09', 1),
(318, '847561203948', '11:14:44', NULL, '2026-05-09', 1),
(319, '120394857612', '11:14:47', NULL, '2026-05-09', 1),
(320, '482193847561', '11:14:49', NULL, '2026-05-09', 1),
(321, '374829105672', '11:14:52', NULL, '2026-05-09', 1),
(322, '384756120948', '11:14:54', NULL, '2026-05-09', 1),
(323, '918273645019', '11:14:57', NULL, '2026-05-09', 1),
(324, '419234021398', '11:14:59', NULL, '2026-05-09', 1),
(325, '102938475610', '11:15:02', NULL, '2026-05-09', 1),
(326, '384756120983', '11:15:06', NULL, '2026-05-09', 1),
(327, '374829105612', '11:15:09', NULL, '2026-05-09', 1),
(328, '564738291023', '11:15:11', NULL, '2026-05-09', 1),
(329, '137245959776', '11:15:18', NULL, '2026-05-09', 1),
(330, '393242823492', '11:15:20', NULL, '2026-05-09', 1),
(331, '342850390531', '11:15:23', NULL, '2026-05-09', 1),
(332, '403586438011', '11:15:26', NULL, '2026-05-09', 1),
(333, '402608150113', '11:15:29', NULL, '2026-05-09', 1),
(334, '138429388020', '11:15:32', NULL, '2026-05-09', 0),
(390, '374829105612', '17:20:10', NULL, '2026-05-11', 1),
(391, '137245959776', '17:20:12', NULL, '2026-05-11', 1),
(392, '564738291045', '17:20:16', NULL, '2026-05-11', 1),
(393, '193840402932', '17:20:20', NULL, '2026-05-11', 1),
(394, '847561203901', '17:20:25', NULL, '2026-05-11', 1),
(395, '938475612309', '17:20:32', NULL, '2026-05-11', 1),
(396, '293847561092', '17:20:36', NULL, '2026-05-11', 0),
(397, '393242823492', '17:20:42', NULL, '2026-05-11', 1),
(398, '293847561209', '17:20:49', NULL, '2026-05-11', 1),
(399, '342850390531', '17:20:52', NULL, '2026-05-11', 1),
(400, '384756120983', '17:20:55', NULL, '2026-05-11', 1),
(401, '593847120394', '17:20:58', NULL, '2026-05-11', 1),
(402, '847561203948', '17:21:04', NULL, '2026-05-11', 1),
(403, '120394857612', '17:21:07', NULL, '2026-05-11', 1),
(404, '138429388020', '17:21:10', NULL, '2026-05-11', 1),
(405, '482193847561', '17:21:14', NULL, '2026-05-11', 1),
(406, '374829105672', '17:21:18', NULL, '2026-05-11', 1),
(407, '384756120948', '17:21:22', NULL, '2026-05-11', 1),
(408, '918273645019', '17:21:24', NULL, '2026-05-11', 1),
(409, '403586438011', '17:21:28', NULL, '2026-05-11', 1),
(410, '402608150113', '17:21:31', NULL, '2026-05-11', 1),
(411, '564738291023', '17:21:49', NULL, '2026-05-11', 1),
(412, '419234021398', '17:21:52', NULL, '2026-05-11', 1),
(413, '102938475610', '17:22:04', NULL, '2026-05-11', 1),
(415, '938475612309', '10:24:58', '14:53:04', '2026-05-13', 1),
(416, '593847120394', '10:25:01', '14:53:09', '2026-05-13', 1),
(417, '918273645098', '10:25:06', '14:52:57', '2026-05-13', 1),
(419, '293847561092', '10:25:19', '14:52:52', '2026-05-13', 0),
(420, '419234021398', '10:25:23', '14:52:46', '2026-05-13', 1),
(421, '193840402932', '10:25:49', '14:52:42', '2026-05-13', 1),
(422, '847561203901', '10:25:54', '14:52:37', '2026-05-13', 1),
(423, '564738291045', '10:25:59', '14:52:25', '2026-05-13', 1),
(424, '564738291023', '10:26:06', '14:52:09', '2026-05-13', 1),
(425, '918273645019', '10:26:10', '14:52:02', '2026-05-13', 1),
(426, '482193847561', '10:26:16', '14:51:11', '2026-05-13', 1),
(427, '384756120948', '10:26:20', '14:51:03', '2026-05-13', 1),
(430, '374829105672', '10:26:35', '14:50:25', '2026-05-13', 1),
(431, '374829105612', '10:26:38', '14:50:15', '2026-05-13', 1),
(432, '120394857612', '10:26:43', '14:53:18', '2026-05-13', 1),
(433, '847561203948', '10:26:47', '14:53:22', '2026-05-13', 1),
(434, '102938475610', '10:26:50', '14:50:46', '2026-05-13', 1),
(435, '384756120983', '10:26:53', '14:51:23', '2026-05-13', 1),
(439, '293847561209', '11:33:19', '14:51:33', '2026-05-13', 1),
(440, '342850390531', '15:33:17', NULL, '2026-05-13', 1),
(441, '402608150113', '16:07:55', NULL, '2026-05-13', 1),
(442, '403586438011', '16:08:02', NULL, '2026-05-13', 1),
(443, '137245959776', '16:08:14', NULL, '2026-05-13', 1),
(444, '847561203948', '17:03:45', NULL, '2026-05-12', 1),
(445, '918273645098', '17:04:09', NULL, '2026-05-12', 1),
(446, '293847561209', '17:04:15', NULL, '2026-05-12', 1),
(447, '342850390531', '17:04:30', NULL, '2026-05-12', 1),
(448, '593847120394', '17:04:36', NULL, '2026-05-12', 1),
(449, '384756120983', '17:04:49', NULL, '2026-05-12', 1),
(450, '393242823492', '17:05:00', NULL, '2026-05-12', 1),
(451, '137245959776', '17:05:04', NULL, '2026-05-12', 1),
(452, '403586438011', '17:05:14', NULL, '2026-05-12', 1),
(453, '138429388020', '17:05:32', NULL, '2026-05-12', 0),
(479, '402608150113', '13:41:33', NULL, '2026-05-14', 1),
(480, '138429388020', '13:41:50', NULL, '2026-05-14', 1),
(481, '403586438011', '13:44:01', NULL, '2026-05-14', 1),
(482, '342850390531', '13:44:05', NULL, '2026-05-14', 1),
(483, '374829105612', '13:44:21', NULL, '2026-05-14', 1),
(485, '137245959776', '14:07:38', NULL, '2026-05-14', 1),
(486, '137245959776', '11:25:26', '14:06:21', '2026-05-15', 2),
(487, '138429388020', '11:27:38', '14:43:07', '2026-05-15', 2),
(488, '402608150113', '11:27:43', '14:44:17', '2026-05-15', 2),
(489, '342850390531', '11:27:47', '14:43:48', '2026-05-15', 2),
(490, '403586438011', '11:27:51', '14:44:07', '2026-05-15', 2),
(491, '374829105612', '11:27:56', '14:43:54', '2026-05-15', 2),
(492, '564738291045', '11:28:01', '14:43:52', '2026-05-15', 2),
(493, '120394857612', '11:28:05', '14:43:45', '2026-05-15', 2),
(494, '419234021398', '11:28:10', '14:43:41', '2026-05-15', 2),
(495, '384756120948', '11:28:15', '14:43:37', '2026-05-15', 2),
(496, '918273645019', '11:28:23', '14:43:33', '2026-05-15', 2),
(497, '482193847561', '11:28:30', '14:43:27', '2026-05-15', 2),
(498, '918273645098', '11:28:35', '14:43:21', '2026-05-15', 2),
(499, '293847561092', '11:28:41', '14:08:02', '2026-05-15', 0),
(500, '102938475610', '11:28:47', '14:43:04', '2026-05-15', 2),
(509, '374829105672', '14:43:12', NULL, '2026-05-15', 1),
(510, '293847561209', '14:43:58', NULL, '2026-05-15', 1),
(511, '847561203948', '14:44:04', NULL, '2026-05-15', 1),
(512, '593847120394', '14:44:21', NULL, '2026-05-15', 1),
(513, '193840402932', '14:44:28', NULL, '2026-05-15', 1),
(514, '384756120983', '14:44:33', NULL, '2026-05-15', 1),
(515, '847561203901', '14:44:36', NULL, '2026-05-15', 1),
(516, '564738291023', '15:56:21', '17:56:21', '2026-05-15', 1),
(540, '564738291023', '04:10:08', '17:56:21', '2026-05-18', 3),
(542, '593847120394', '04:13:13', '17:56:21', '2026-05-18', 3),
(543, '847561203901', '05:12:12', NULL, '2026-05-18', 1),
(544, '137245959776', '05:12:24', NULL, '2026-05-18', 1),
(545, '384756120983', '13:02:39', '19:02:39', '2026-05-19', 3),
(546, '120394857612', '13:34:18', NULL, '2026-05-19', 1),
(547, '293847561092', '13:55:46', NULL, '2026-05-19', 0),
(548, '137245959776', '13:57:23', '19:39:59', '2026-05-19', 1),
(549, '918273645098', '14:39:31', '19:39:59', '2026-05-19', 1),
(550, '374829105672', '14:39:59', '19:39:59', '2026-05-19', 1),
(566, '137245959776', '15:53:13', '19:39:59', '2026-05-20', 3),
(567, '120394857612', '15:53:20', '19:39:59', '2026-05-20', 3),
(568, '293847561209', '15:53:44', '19:39:59', '2026-05-20', 3),
(569, '374829105612', '15:53:49', '19:39:59', '2026-05-20', 3);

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
(1, 'attendance_mode', 'AUTO', '2026-05-14 11:41:08'),
(2, 'student_picfolder', '\\\\Amsloa-2026\\id', '2026-05-14 10:58:32'),
(3, 'sms_mode', 'BOTH', '2026-05-20 17:47:15'),
(26, 'subscription_mode', 'AUTO', '2026-05-20 15:59:42'),
(151, 'sms_timein_template', 'LYCEUM OF ALABANG: Good day, your child {STUDENT_NAME} has safely arrived at school at {TIME} on {DATE}.', '2026-05-11 09:11:24'),
(152, 'sms_timeout_template', 'LYCEUM OF ALABANG: Good day, your child {STUDENT_NAME} has left the school at {TIME} on {DATE}.', '2026-05-11 09:11:24');

-- --------------------------------------------------------

--
-- Table structure for table `sms_failure_log`
--

CREATE TABLE `sms_failure_log` (
  `fail_id` int(255) NOT NULL,
  `attendance_id` int(11) NOT NULL,
  `fail_reason` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sms_failure_log`
--

INSERT INTO `sms_failure_log` (`fail_id`, `attendance_id`, `fail_reason`) VALUES
(1, 218, 'Modem timeout'),
(2, 213, 'Modem timeout'),
(3, 226, 'Modem timeout'),
(4, 229, 'Modem timeout'),
(5, 226, 'Modem timeout'),
(6, 229, 'Modem timeout'),
(7, 229, 'Modem timeout'),
(8, 229, 'Modem timeout'),
(9, 226, 'Modem timeout'),
(10, 226, 'Modem timeout'),
(11, 229, 'TIMEOUT'),
(12, 229, 'TIMEOUT'),
(13, 540, 'Received -> To: +639611250405  Msg: LYCEUM OF ALABANG: Good day, your child CarloSMS:+639489997622|LYCEUM OF ALABANG: Good day, your child Jacob Rivera has safely arrived at school at 04:10 AM on May 18, 2026.\r\nMessage sent (Ctrl+Z)\r\nSEND ERROR:  \r\nERROR'),
(14, 542, 'TIMEOUT: Received -> To: +639611250405  M'),
(15, 540, 'TIMEOUT: Message sent (Ctrl+Z)'),
(16, 542, 'TIMEOUT: Message sent (Ctrl+Z)'),
(17, 543, 'Received -> To: +639489997622  Msg: LYCEUM OF ALABANG: Good day, your child JacobSMS:+639489997622|LYCEUM OF ALABANG: Good day, your child Hannah Lopez has safely arrived at school at 05:12 AM on May 18, 2026.\r\nMessage sent (Ctrl+Z)\r\nSEND ERROR:  \r\nERROR'),
(18, 540, 'TIMEOUT: Received -> To: +639489997622  M'),
(19, 540, 'TIMEOUT: Received -> To: +639489997622  M'),
(20, 542, 'TIMEOUT: Received -> To: +639611250405  M'),
(21, 542, 'TIMEOUT: Received -> To: +639611250405  M'),
(22, 542, 'TIMEOUT: Received -> To: +639611250405  M'),
(23, 545, 'TIMEOUT: Received -> To: +639611250405  M'),
(24, 545, 'TIMEOUT: Received -> To: +639506505896  M'),
(25, 546, 'TIMEOUT: Received -> To: +639611250405  M'),
(26, 546, 'TIMEOUT: Received -> To: +639506505896  M'),
(27, 554, 'TIMEOUT: No response from Arduino'),
(28, 554, 'TIMEOUT: No response from Arduino'),
(29, 554, 'TIMEOUT: No response from Arduino'),
(30, 554, 'TIMEOUT: No response from Arduino'),
(31, 554, 'TIMEOUT: No response from Arduino'),
(32, 554, 'TIMEOUT: No response from Arduino'),
(33, 554, 'TIMEOUT: No response from Arduino'),
(34, 554, 'TIMEOUT: No response from Arduino'),
(35, 554, 'TIMEOUT: No response from Arduino'),
(36, 554, 'TIMEOUT: No response from Arduino'),
(37, 555, 'TIMEOUT: No response from Arduino'),
(38, 555, 'TIMEOUT: No response from Arduino');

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
(1, '393242823492', 'Maximiliano Rutherford III', 11, 'STEM', '2025-2026', '123 Rizal St., Manila', 'Male', 'Maria dela Cruz', '9765292624'),
(2, '138429388020', 'Maria Santos', 11, 'STEM', '2025-2026', '456 Bonifacio Ave., Manila', 'Female', 'Pedro Santos', '9310987228'),
(4, '342850390531', 'Ana Gomez', 12, 'ABM', '2025-2026', '321 Luna St., Pasay', 'Female', 'Luis Gomez', '9626697796'),
(5, '137245959776', 'Carlos Mendoza', 11, 'HUMSS', '2025-2026', '654 Aguinaldo Rd., Makati', 'Male', 'Rosa Mendoza', '9611250405'),
(6, '193840402932', 'Sofia Villanueva', 11, 'TVL-ICT', '2025-2026', '987 Quezon Ave., Caloocan', 'Female', 'Ramon Villanueva', '9506505896'),
(7, '402608150113', 'Miguel Torres', 12, 'TVL-ICT', '2025-2026', '147 Shaw Blvd., Mandaluyong', 'Male', 'Elena Torres', '9489997622'),
(8, '419234021398', 'Isabella Flores', 12, 'TVL-HE', '2025-2026', '258 EDSA, Pasig', 'Female', 'Dante Flores', '9506505896'),
(9, '482193847561', 'Liam Cruz', 3, NULL, '2025-2026', 'Manila', 'Male', 'Rosa Cruz', '9611250405'),
(10, '593847120394', 'Sophia Reyes', 6, NULL, '2025-2026', 'Quezon City', 'Female', 'Mario Reyes', '9611250405'),
(11, '120394857612', 'Ethan Santos', 8, NULL, '2025-2026', 'Makati', 'Male', 'Liza Santos', '9506505896'),
(12, '938475612309', 'Mia Garcia', 10, NULL, '2025-2026', 'Pasig', 'Female', 'Peter Garcia', '9611250405'),
(13, '847561203948', 'Noah Mendoza', 2, NULL, '2025-2026', 'Taguig', 'Male', 'Ana Mendoza', '9611250405'),
(14, '293847561209', 'Ava Bautista', 5, NULL, '2025-2026', 'Caloocan', 'Female', 'Juan Bautista', '9611250405'),
(15, '384756120948', 'Lucas Ramos', 7, 'NULL', '2025-2026', 'Manila', 'Male', 'Carla Ramos', '9489997622'),
(16, '564738291045', 'Isabella Torres', 9, 'NULL', '2025-2026', 'Pasay', 'Female', 'Diego Torres', '9489997622'),
(17, '918273645019', 'James Flores', 4, NULL, '2025-2026', 'Mandaluyong', 'Male', 'Maria Flores', '9611250405'),
(18, '374829105672', 'Emily Navarro', 1, 'NULL', '2025-2026', 'Marikina', 'Female', 'Jose Navarro', '9489997622'),
(19, '102938475610', 'Daniel Villanueva', 11, 'STEM', '2025-2026', 'Quezon City', 'Male', 'Ramon Villanueva', '9611250405'),
(20, '293847561092', 'Chloe Aquino', 12, 'ABM', '2025-2026', 'Manila', 'Female', 'Luis Aquino', '9489997622'),
(21, '384756120983', 'Matthew Castro', 11, 'HUMMS', '2025-2026', 'Pasig', 'Male', 'Elena Castro', '9506505896'),
(22, '918273645098', 'Olivia Diaz', 12, 'GAS', '2025-2026', 'Makati', 'Female', 'Marco Diaz', '9489997622'),
(23, '564738291023', 'Jacob Rivera', 11, 'TVL-ICT', '2025-2026', 'Taguig', 'Male', 'Nina Rivera', '9489997622'),
(24, '847561203901', 'Hannah Lopez', 12, 'TVL-HE', '2025-2026', 'Pasay', 'Female', 'Carlo Lopez', '9489997622'),
(25, '374829105612', 'Joshua Gomez', 11, 'TVL-IA', '2025-2026', 'Caloocan', 'Male', 'Rosa Gomez', '9611250405'),
(26, '918273645011', 'Grace Perez', 12, 'STEM', '2025-2026', 'Marikina', 'Female', 'Pablo Perez', '9911216330'),
(27, '293847561078', 'Andrew Ramos', 11, 'ABM', '2025-2026', 'Manila', 'Male', 'Liza Ramos', '9911216330'),
(28, '384756120977', 'Sofia Santos', 12, 'HUMMS', '2025-2026', 'Quezon City', 'Female', 'Pedro Santos', '9911216330'),
(29, '102938475611', 'Caleb Cruz', 7, NULL, '2025-2026', 'Taguig', 'Male', 'Rosa Cruz', '9911216330'),
(30, '102938475612', 'Ella Garcia', 8, NULL, '2025-2026', 'Makati', 'Female', 'Juan Garcia', '9911216330'),
(31, '102938475613', 'Nathan Reyes', 9, NULL, '2025-2026', 'Pasig', 'Male', 'Maria Reyes', '9911216330'),
(32, '102938475614', 'Lily Mendoza', 10, NULL, '2025-2026', 'Manila', 'Female', 'Jose Mendoza', '9911216330'),
(33, '102938475615', 'Ryan Bautista', 5, NULL, '2025-2026', 'Quezon City', 'Male', 'Carla Bautista', '9911216330'),
(34, '102938475616', 'Zoe Ramos', 6, NULL, '2025-2026', 'Pasay', 'Female', 'Diego Ramos', '9911216330'),
(35, '102938475617', 'Dylan Torres', 3, NULL, '2025-2026', 'Caloocan', 'Male', 'Elena Torres', '9911216330'),
(36, '102938475618', 'Aria Flores', 4, NULL, '2025-2026', 'Marikina', 'Female', 'Marco Flores', '9911216330'),
(37, '102938475619', 'Sebastian Navarro', 2, NULL, '2025-2026', 'Mandaluyong', 'Male', 'Ana Navarro', '9911216330'),
(38, '102938475620', 'Harper Diaz', 1, NULL, '2025-2026', 'Taguig', 'Female', 'Luis Diaz', '9911216330'),
(39, '102938475621', 'Aaron Cruz', 11, 'GAS', '2025-2026', 'Manila', 'Male', 'Rosa Cruz', '9911216330'),
(40, '102938475622', 'Bianca Reyes', 12, 'TVL-ICT', '2025-2026', 'Quezon City', 'Female', 'Mario Reyes', '9911216330'),
(41, '102938475623', 'Carlos Santos', 11, 'TVL-HE', '2025-2026', 'Makati', 'Male', 'Liza Santos', '9911216330'),
(42, '102938475624', 'Diana Garcia', 12, 'TVL-IA', '2025-2026', 'Pasig', 'Female', 'Pedro Garcia', '9911216330'),
(43, '102938475625', 'Edward Mendoza', 11, 'STEM', '2025-2026', 'Taguig', 'Male', 'Ana Mendoza', '9911216330'),
(44, '102938475626', 'Faith Bautista', 12, 'ABM', '2025-2026', 'Caloocan', 'Female', 'Juan Bautista', '9911216330'),
(45, '102938475627', 'George Ramos', 11, 'HUMMS', '2025-2026', 'Manila', 'Male', 'Carla Ramos', '9911216330'),
(46, '102938475628', 'Hazel Torres', 12, 'GAS', '2025-2026', 'Pasay', 'Female', 'Diego Torres', '9911216330'),
(47, '102938475629', 'Ivan Flores', 11, 'TVL-ICT', '2025-2026', 'Mandaluyong', 'Male', 'Maria Flores', '9911216330'),
(48, '102938475630', 'Jasmine Navarro', 12, 'TVL-HE', '2025-2026', 'Marikina', 'Female', 'Jose Navarro', '9911216330'),
(49, '102938475631', 'Kevin Diaz', 4, NULL, '2025-2026', 'Taguig', 'Male', 'Luis Diaz', '9911216330'),
(50, '102938475632', 'Lara Cruz', 6, NULL, '2025-2026', 'Manila', 'Female', 'Rosa Cruz', '9911216330'),
(51, '102938475633', 'Mark Reyes', 8, NULL, '2025-2026', 'Quezon City', 'Male', 'Mario Reyes', '9911216330'),
(52, '102938475634', 'Nina Santos', 10, NULL, '2025-2026', 'Makati', 'Female', 'Liza Santos', '9911216330'),
(53, '102938475635', 'Oscar Garcia', 9, NULL, '2025-2026', 'Pasig', 'Male', 'Pedro Garcia', '9911216330'),
(54, '102938475636', 'Paula Mendoza', 7, NULL, '2025-2026', 'Taguig', 'Female', 'Ana Mendoza', '9911216330'),
(55, '102938475637', 'Quinn Bautista', 5, NULL, '2025-2026', 'Caloocan', 'Male', 'Juan Bautista', '9911216330'),
(56, '102938475638', 'Rina Ramos', 3, NULL, '2025-2026', 'Manila', 'Female', 'Carla Ramos', '9911216330'),
(57, '102938475639', 'Sam Torres', 2, NULL, '2025-2026', 'Pasay', 'Male', 'Diego Torres', '9911216330'),
(58, '102938475640', 'Tina Flores', 1, NULL, '2025-2026', 'Mandaluyong', 'Female', 'Maria Flores', '9911216330'),
(59, '233223322', 'Fritz Baider', 11, 'ABM', '2025 - 2026', 'afasdfbfab', 'MALE', 'ALMA', '9911216330');

-- --------------------------------------------------------

--
-- Table structure for table `subscription_table`
--

CREATE TABLE `subscription_table` (
  `SUBSCRIPTION_ID` int(11) NOT NULL,
  `LRN` varchar(12) NOT NULL,
  `SUBSCRIPTION_PLAN` varchar(255) NOT NULL,
  `SUBSCRIPTION_START` date DEFAULT NULL,
  `SUBSCRIPTION_EXPIRY` date DEFAULT NULL,
  `Status` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `subscription_table`
--

INSERT INTO `subscription_table` (`SUBSCRIPTION_ID`, `LRN`, `SUBSCRIPTION_PLAN`, `SUBSCRIPTION_START`, `SUBSCRIPTION_EXPIRY`, `Status`) VALUES
(4, '137245959776', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(5, '342850390531', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(6, '918273645019', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(7, '374829105612', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(8, '374829105672', '3 MONTHS', '2026-05-08', '2026-09-08', 'Active'),
(10, '564738291023', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(11, '564738291045', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(12, '384756120948', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(13, '918273645098', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(14, '402608150113', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(15, '193840402932', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(16, '120394857612', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(17, '938475612309', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(18, '482193847561', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(19, '293847561209', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(20, '847561203948', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(21, '593847120394', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(22, '419234021398', '10 MONTHS', '2026-05-08', '2027-03-08', 'Active'),
(23, '102938475610', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(24, '847561203901', '1 MONTH', '2026-05-08', '2026-06-08', 'Active'),
(29, '564738291023', '3 MONTHS', '2027-04-13', '2026-07-13', 'Active'),
(37, '384756120983', '10 MONTHS', '2026-05-11', '2027-03-11', 'Active'),
(38, '393242823492', '1 MONTH', '2026-05-11', '2026-06-11', 'Active'),
(39, '403586438011', '3 MONTHS', '2026-05-11', '2026-08-11', ''),
(40, '102938475635', '1 MONTH', '2026-05-11', '2026-06-11', 'Active'),
(41, '138429388020', '1 MONTH', '2026-05-11', '2026-06-11', 'Active'),
(42, '102938475622', '10 MONTHS', '2026-05-13', '2027-03-13', 'Active');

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
-- Indexes for table `sms_failure_log`
--
ALTER TABLE `sms_failure_log`
  ADD PRIMARY KEY (`fail_id`);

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
  MODIFY `ANNOUNCEMENT_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `attendance_table`
--
ALTER TABLE `attendance_table`
  MODIFY `ATTENDANCE_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=570;

--
-- AUTO_INCREMENT for table `settings_table`
--
ALTER TABLE `settings_table`
  MODIFY `SETTING_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=327;

--
-- AUTO_INCREMENT for table `sms_failure_log`
--
ALTER TABLE `sms_failure_log`
  MODIFY `fail_id` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=39;

--
-- AUTO_INCREMENT for table `sms_table`
--
ALTER TABLE `sms_table`
  MODIFY `SMS_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `student_table`
--
ALTER TABLE `student_table`
  MODIFY `STUDENT_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=77;

--
-- AUTO_INCREMENT for table `subscription_table`
--
ALTER TABLE `subscription_table`
  MODIFY `SUBSCRIPTION_ID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=43;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

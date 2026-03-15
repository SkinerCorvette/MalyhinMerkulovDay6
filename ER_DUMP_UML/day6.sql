-- MySQL dump 10.13  Distrib 8.0.42, for Win64 (x86_64)
--
-- Host: cfif31.ru    Database: ISPr25-21_MerkulovAR_Tiicket3
-- ------------------------------------------------------
-- Server version	8.0.45-0ubuntu0.24.04.1

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `Cars`
--

DROP TABLE IF EXISTS `Cars`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Cars` (
  `idCars` int NOT NULL AUTO_INCREMENT,
  `Brand` varchar(45) NOT NULL,
  `Model` varchar(45) NOT NULL,
  `Type_id` int NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  PRIMARY KEY (`idCars`),
  KEY `From cars to type_idx` (`Type_id`),
  CONSTRAINT `From cars to type` FOREIGN KEY (`Type_id`) REFERENCES `Type` (`idType`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Cars`
--

LOCK TABLES `Cars` WRITE;
/*!40000 ALTER TABLE `Cars` DISABLE KEYS */;
INSERT INTO `Cars` VALUES (1,'LADA','Priora',2,300000.00),(2,'KIA','RIO',1,750000.00),(3,'Hyndai','Solaris',2,670000.00),(4,'LADA','Priora',3,250000.00),(5,'Hyndai','Solaris',1,570000.00),(6,'KIA','RIO',2,680000.00),(7,'LADA','2115',2,130000.00),(8,'LADA','Priora',1,240000.00),(9,'Hyndai','Solaris',2,590000.00),(10,'LADA','2114',1,120000.00);
/*!40000 ALTER TABLE `Cars` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Clients`
--

DROP TABLE IF EXISTS `Clients`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Clients` (
  `idClients` int NOT NULL AUTO_INCREMENT,
  `Surname` varchar(45) NOT NULL,
  `Name` varchar(45) NOT NULL,
  `Last` varchar(45) NOT NULL,
  `Number` bigint NOT NULL,
  PRIMARY KEY (`idClients`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Clients`
--

LOCK TABLES `Clients` WRITE;
/*!40000 ALTER TABLE `Clients` DISABLE KEYS */;
INSERT INTO `Clients` VALUES (1,'Кузьмин','Дмитрий','Александрович',79879991122),(2,'Лысов','Валерий','Олегович',79879991133),(3,'Самарина','София','Васильевна',79279991124),(4,'Щербаков','Никита','Алексеевич',79879991125),(5,'Хольская','Ангелина','Владиславовна',79872341124),(6,'Ильясова','Юлия','Ренатовна',79279991124),(7,'Кацимон','Татьяна','Павловна',79871231124),(8,'Бойкова','Кристина','Андреевна',79379991126),(9,'Аристархова','Наталья','Валерьевна',79999991127),(10,'Данилова','Диана','Александровна',79879991123);
/*!40000 ALTER TABLE `Clients` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `SellOut`
--

DROP TABLE IF EXISTS `SellOut`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `SellOut` (
  `idSellOut` int NOT NULL AUTO_INCREMENT,
  `Cars_id` int NOT NULL,
  `Sellers_id` int NOT NULL,
  `Clients_id` int NOT NULL,
  `DateOfSale` varchar(45) NOT NULL,
  PRIMARY KEY (`idSellOut`),
  KEY `From sell to sellers_idx` (`Sellers_id`),
  KEY `From sell to cars_idx` (`Cars_id`),
  KEY `From sell to clients_idx` (`Clients_id`),
  CONSTRAINT `From sell to cars` FOREIGN KEY (`Cars_id`) REFERENCES `Cars` (`idCars`),
  CONSTRAINT `From sell to clients` FOREIGN KEY (`Clients_id`) REFERENCES `Clients` (`idClients`),
  CONSTRAINT `From sell to sellers` FOREIGN KEY (`Sellers_id`) REFERENCES `Sellers` (`idSellers`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `SellOut`
--

LOCK TABLES `SellOut` WRITE;
/*!40000 ALTER TABLE `SellOut` DISABLE KEYS */;
INSERT INTO `SellOut` VALUES (1,1,1,1,'2020-05-07'),(2,4,1,2,'2020-05-08'),(3,7,1,3,'2020-05-09'),(4,9,2,4,'2020-05-10'),(5,3,2,5,'2020-05-11'),(6,6,2,6,'2020-05-12'),(7,8,3,7,'2020-05-13'),(8,5,3,8,'2020-05-14'),(9,10,3,9,'2020-05-15'),(10,2,3,10,'2020-05-16');
/*!40000 ALTER TABLE `SellOut` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Sellers`
--

DROP TABLE IF EXISTS `Sellers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Sellers` (
  `idSellers` int NOT NULL AUTO_INCREMENT,
  `Surname` varchar(45) NOT NULL,
  `Name` varchar(45) NOT NULL,
  `Last` varchar(45) NOT NULL,
  `Login` varchar(45) NOT NULL,
  `Password` varchar(45) NOT NULL,
  PRIMARY KEY (`idSellers`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Sellers`
--

LOCK TABLES `Sellers` WRITE;
/*!40000 ALTER TABLE `Sellers` DISABLE KEYS */;
INSERT INTO `Sellers` VALUES (1,'Иванова','Олеся','Алексеевна','lesy','lesya_1999'),(2,'Самойлова','Ирина','Анатольевна','irina','irina_2000'),(3,'Соловьев','Артем','Николаевич','artem','irina_2001');
/*!40000 ALTER TABLE `Sellers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Type`
--

DROP TABLE IF EXISTS `Type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Type` (
  `idType` int NOT NULL AUTO_INCREMENT,
  `Type_name` varchar(45) NOT NULL,
  PRIMARY KEY (`idType`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Type`
--

LOCK TABLES `Type` WRITE;
/*!40000 ALTER TABLE `Type` DISABLE KEYS */;
INSERT INTO `Type` VALUES (1,'Хэтчбек'),(2,'Седан'),(3,'Универсал');
/*!40000 ALTER TABLE `Type` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-03-15 18:13:18

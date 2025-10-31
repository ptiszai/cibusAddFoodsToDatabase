-- MySQL dump 10.13  Distrib 8.0.44, for Win64 (x86_64)
--
-- Host: localhost    Database: cibushungaricus_db2
-- ------------------------------------------------------
-- Server version	8.4.2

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
-- Table structure for table `callergiak`
--

DROP TABLE IF EXISTS `callergiak`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `callergiak` (
  `id` int NOT NULL AUTO_INCREMENT,
  `allergianev` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_520_ci NOT NULL,
  `allergiaLeiras` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_520_ci DEFAULT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `id_UNIQUE` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_520_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `callergiak`
--

LOCK TABLES `callergiak` WRITE;
/*!40000 ALTER TABLE `callergiak` DISABLE KEYS */;
INSERT INTO `callergiak` VALUES (1,'nincs','nincs'),(2,'Glutént tartalmazó gabonafélék','Glutént tartalmazó gabonafélék (azaz búza, rozs, árpa, zab, tönkölybúza, kamut, illetve hibridizált fajtái) és a belőlü készült termékek, kivéve:k\\na) búzából készült glükózszirup, beleértve a dextrózt is;\\nb) búzából készült maltodextrin;\\nc) árpából készült glükózszirup;\\nd) alkoholpárlatok – így például mezőgazdasági eredetű etil-alkohol – készítéséhez használt gabonafélék.'),(3,'Rákfélék és a belőlük készült termékek',NULL),(4,'Tojás és a belőle készült termékek',NULL),(5,'Hal és a belőle készült termékek','a) vitaminok vagy karotinoidkészítmények hordozójaként használt halenyv;\\nb) a sör és a bor derítőanyagaként használt halenyv vagy vizahólyag.'),(6,'Földimogyoró és a belőle készült termékek',NULL),(7,'Szójabab és a belőle készült termékek','a) teljes mértékben finomított szójababolaj és zsír;\\nb) szójababból származó természetes vegyes tokoferolok (E306), természetes D-alfa tokoferol, természetes D-alfa tokoferol-acetát, természetes D-alfa tokoferol-szukcinát;\\nc) szójabab olajából nyert fitoszterolok és fitoszterol-észterek;\\nd) szójabab olajából nyert szterolokból előállított fitosztanol-észter.'),(8,'Tej és az abból készült termékek','a) alkoholpárlatok – így például mezőgazdasági eredetű etil-alkohol – készítéséhez használt tejsavó;\\nb) laktit.'),(9,'Diófélék','Diófélék, azaz mandula (Amygdalus communis L. ), mogyoró (Corylus avellana), dió (Juglans regia), kesudió (Anacardium occidentale),\\n pekándió (Carya illinoinensis [Wangenh.] K. Koch), brazil dió (Bertholletia excelsa), pisztácia (Pistacia vera), makadámia vagy queenslandi dió (Macadamia ternifolia) és a belőlük készült termékek,\\n kivéve az alkoholpárlatok – így például mezőgazdasági eredetű etil-alkohol – készítéséhez használt csonthéjasok.'),(10,'Zeller és a belőle készült termékek',NULL),(11,'Mustár és a belőle készült termékek',NULL),(12,'Szezámmag és a belőle készült termékek.',NULL),(13,'Kén-dioxid és az SO2-ben kifejezett szulfitok','Kén-dioxid és az SO2-ben kifejezett szulfitok 10 mg/kg, illetve 10 mg/liter összkoncentrációt meghaladó mennyiségben; a számítást a fogyasztásra kész termékekre vagy a gyártó utasítása alapján elkészített termékekre vonatkozóan kell elvégezni.'),(14,'Csillagfürt és a belőle készült termékek',NULL),(15,'Puhatestűek és a belőlük készült termékek',NULL);
/*!40000 ALTER TABLE `callergiak` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-10-30  9:48:17

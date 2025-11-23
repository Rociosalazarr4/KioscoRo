-- MySQL dump 10.13  Distrib 8.0.19, for Win64 (x86_64)
--
-- Host: localhost    Database: kiosco
-- ------------------------------------------------------
-- Server version	9.3.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `cliente`
--

DROP TABLE IF EXISTS `cliente`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cliente` (
  `dni` int NOT NULL,
  `nombre` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `telefono` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  `apellido` varchar(100) NOT NULL,
  PRIMARY KEY (`dni`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cliente`
--

LOCK TABLES `cliente` WRITE;
/*!40000 ALTER TABLE `cliente` DISABLE KEYS */;
INSERT INTO `cliente` VALUES (31560534,'vero','2915778962','zapata'),(46268897,'Mia','2914277702','lepun'),(46459401,'lara','2915231654','lareishon'),(46480032,'micaela','2914382836','Salazar'),(47420788,'Brisa','2914739005','lepun');
/*!40000 ALTER TABLE `cliente` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `compra`
--

DROP TABLE IF EXISTS `compra`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `compra` (
  `fecha` datetime NOT NULL,
  `id_usuario` int NOT NULL,
  `iva` decimal(10,0) NOT NULL,
  `precio_neto` decimal(10,0) NOT NULL,
  `cuit_proveedor` varchar(100) NOT NULL,
  `total` decimal(10,0) NOT NULL,
  `precio_cobrado` decimal(10,0) NOT NULL,
  `nro_factura` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`nro_factura`),
  KEY `compra_proveedor_FK` (`cuit_proveedor`),
  KEY `compra_usuario_FK_1` (`id_usuario`),
  CONSTRAINT `compra_proveedor_FK` FOREIGN KEY (`cuit_proveedor`) REFERENCES `proveedor` (`cuit`),
  CONSTRAINT `compra_usuario_FK` FOREIGN KEY (`id_usuario`) REFERENCES `usuario` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `compra`
--

LOCK TABLES `compra` WRITE;
/*!40000 ALTER TABLE `compra` DISABLE KEYS */;
INSERT INTO `compra` VALUES ('2025-11-22 16:11:04',2,0,90862,'23060597944',90862,90862,13);
/*!40000 ALTER TABLE `compra` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `cuentacorriente`
--

DROP TABLE IF EXISTS `cuentacorriente`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cuentacorriente` (
  `nro_cuenta` int NOT NULL AUTO_INCREMENT,
  `fecha_creacion` datetime NOT NULL,
  `DniCliente` int NOT NULL,
  `saldo` decimal(10,0) DEFAULT NULL,
  `saldo_maximo` decimal(10,0) NOT NULL,
  `id_usuario` int NOT NULL,
  PRIMARY KEY (`nro_cuenta`),
  KEY `cuentacorriente_cliente_FK` (`DniCliente`),
  KEY `cuentacorriente_usuario_FK` (`id_usuario`),
  CONSTRAINT `cuentacorriente_cliente_FK` FOREIGN KEY (`DniCliente`) REFERENCES `cliente` (`dni`),
  CONSTRAINT `cuentacorriente_usuario_FK` FOREIGN KEY (`id_usuario`) REFERENCES `usuario` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cuentacorriente`
--

LOCK TABLES `cuentacorriente` WRITE;
/*!40000 ALTER TABLE `cuentacorriente` DISABLE KEYS */;
INSERT INTO `cuentacorriente` VALUES (1,'2025-10-27 00:00:00',46480032,10000,15,2),(5,'2025-11-03 15:10:16',46268897,100,50,1),(8,'2025-11-03 15:31:46',47420788,100,50,1),(14,'2025-11-12 05:04:49',46459401,1000,2000,1),(16,'2025-11-12 14:46:57',31560534,100,1000,2);
/*!40000 ALTER TABLE `cuentacorriente` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detalle_compra`
--

DROP TABLE IF EXISTS `detalle_compra`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detalle_compra` (
  `nro_compra` int NOT NULL AUTO_INCREMENT,
  `cantidad` int NOT NULL,
  `precio_compra_unitario` decimal(10,0) NOT NULL,
  `codigo_producto` int NOT NULL,
  `nro_factura` int NOT NULL,
  `id_usuario` int NOT NULL,
  `sub_total` decimal(10,0) NOT NULL,
  PRIMARY KEY (`nro_factura`,`codigo_producto`,`nro_compra`),
  UNIQUE KEY `detalle_compra_unique` (`nro_compra`),
  KEY `detalle_compra_producto_FK` (`codigo_producto`),
  CONSTRAINT `detalle_compra_compra_FK` FOREIGN KEY (`nro_factura`) REFERENCES `compra` (`nro_factura`),
  CONSTRAINT `detalle_compra_producto_FK` FOREIGN KEY (`codigo_producto`) REFERENCES `producto` (`codigo`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detalle_compra`
--

LOCK TABLES `detalle_compra` WRITE;
/*!40000 ALTER TABLE `detalle_compra` DISABLE KEYS */;
INSERT INTO `detalle_compra` VALUES (3,80,174,8604,13,2,13885);
/*!40000 ALTER TABLE `detalle_compra` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detalle_venta`
--

DROP TABLE IF EXISTS `detalle_venta`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detalle_venta` (
  `cantidad` int NOT NULL,
  `precio_venta` double NOT NULL,
  `nro_venta` int NOT NULL AUTO_INCREMENT,
  `codigo_producto` int NOT NULL,
  `nro_factura` int NOT NULL,
  PRIMARY KEY (`nro_venta`,`codigo_producto`,`nro_factura`),
  KEY `datalle_venta_venta_FK` (`nro_factura`),
  KEY `datalle_venta_producto_FK` (`codigo_producto`),
  CONSTRAINT `datalle_venta_producto_FK` FOREIGN KEY (`codigo_producto`) REFERENCES `producto` (`codigo`),
  CONSTRAINT `datalle_venta_venta_FK` FOREIGN KEY (`nro_factura`) REFERENCES `venta` (`nro_factura`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detalle_venta`
--

LOCK TABLES `detalle_venta` WRITE;
/*!40000 ALTER TABLE `detalle_venta` DISABLE KEYS */;
INSERT INTO `detalle_venta` VALUES (80,300,1,8604,1),(6,173.56,2,8604,7);
/*!40000 ALTER TABLE `detalle_venta` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `movimiento`
--

DROP TABLE IF EXISTS `movimiento`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `movimiento` (
  `fecha` datetime NOT NULL,
  `nro_transaccion` int NOT NULL AUTO_INCREMENT,
  `nro_cuenta` int NOT NULL,
  `debe` float NOT NULL,
  `haber` float NOT NULL,
  `descripcion` varchar(100) NOT NULL,
  PRIMARY KEY (`nro_transaccion`),
  KEY `movimiento_cuentacorriente_FK` (`nro_cuenta`),
  CONSTRAINT `movimiento_cuentacorriente_FK` FOREIGN KEY (`nro_cuenta`) REFERENCES `cuentacorriente` (`nro_cuenta`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `movimiento`
--

LOCK TABLES `movimiento` WRITE;
/*!40000 ALTER TABLE `movimiento` DISABLE KEYS */;
INSERT INTO `movimiento` VALUES ('2025-10-30 00:00:00',1,1,300,0,'alfajor'),('2025-11-23 11:43:08',6,14,2000,1041,'alfajores grandiosos');
/*!40000 ALTER TABLE `movimiento` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `producto`
--

DROP TABLE IF EXISTS `producto`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `producto` (
  `nombre` varchar(100) NOT NULL,
  `precio_costo` decimal(10,0) NOT NULL,
  `precio_compra_actual` decimal(10,0) NOT NULL,
  `stock_maximo` int NOT NULL,
  `precio_venta` decimal(10,0) NOT NULL,
  `stock_actual` int DEFAULT NULL,
  `stock_minimo` int NOT NULL,
  `codigo` int NOT NULL,
  PRIMARY KEY (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `producto`
--

LOCK TABLES `producto` WRITE;
/*!40000 ALTER TABLE `producto` DISABLE KEYS */;
INSERT INTO `producto` VALUES ('Huevo kinder sorpresa',5750,5750,100,8500,40,10,4201),('Alf-grandioso',174,174,10,300,0,6,8604);
/*!40000 ALTER TABLE `producto` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `provee_producto`
--

DROP TABLE IF EXISTS `provee_producto`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `provee_producto` (
  `id` int NOT NULL,
  `fecha` date NOT NULL,
  `cantidad` int NOT NULL,
  `codigo_producto` int NOT NULL,
  `cuit_proveedor` varchar(100) NOT NULL,
  KEY `provee_producto_producto_FK` (`codigo_producto`),
  KEY `provee_producto_proveedor_FK` (`cuit_proveedor`),
  CONSTRAINT `provee_producto_producto_FK` FOREIGN KEY (`codigo_producto`) REFERENCES `producto` (`codigo`),
  CONSTRAINT `provee_producto_proveedor_FK` FOREIGN KEY (`cuit_proveedor`) REFERENCES `proveedor` (`cuit`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `provee_producto`
--

LOCK TABLES `provee_producto` WRITE;
/*!40000 ALTER TABLE `provee_producto` DISABLE KEYS */;
INSERT INTO `provee_producto` VALUES (2,'2025-11-19',80,8604,'23060597944');
/*!40000 ALTER TABLE `provee_producto` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `proveedor`
--

DROP TABLE IF EXISTS `proveedor`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `proveedor` (
  `nombre` varchar(100) NOT NULL,
  `cuit` varchar(100) NOT NULL,
  `telefono` varchar(100) NOT NULL,
  `domicilio` varchar(100) NOT NULL,
  PRIMARY KEY (`cuit`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `proveedor`
--

LOCK TABLES `proveedor` WRITE;
/*!40000 ALTER TABLE `proveedor` DISABLE KEYS */;
INSERT INTO `proveedor` VALUES ('Gattari Nora Mabel','23060597944','2914485836','santa fe 1385');
/*!40000 ALTER TABLE `proveedor` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tipousuario`
--

DROP TABLE IF EXISTS `tipousuario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tipousuario` (
  `Rol` varchar(100) NOT NULL,
  `ID` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tipousuario`
--

LOCK TABLES `tipousuario` WRITE;
/*!40000 ALTER TABLE `tipousuario` DISABLE KEYS */;
INSERT INTO `tipousuario` VALUES ('Administrador',1),('usuario comun',2),('Master',3),('Empleado',5);
/*!40000 ALTER TABLE `tipousuario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuario`
--

DROP TABLE IF EXISTS `usuario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuario` (
  `ID` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `Contraseña` varchar(100) NOT NULL,
  `idTipoUser` int NOT NULL,
  `dni` int NOT NULL,
  PRIMARY KEY (`ID`),
  KEY `usuario_tipousuario_FK` (`idTipoUser`),
  CONSTRAINT `usuario_tipousuario_FK` FOREIGN KEY (`idTipoUser`) REFERENCES `tipousuario` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuario`
--

LOCK TABLES `usuario` WRITE;
/*!40000 ALTER TABLE `usuario` DISABLE KEYS */;
INSERT INTO `usuario` VALUES (1,'Vanesa','Hijos2025',1,33799123),(2,'Rocio','comida123',2,47480401);
/*!40000 ALTER TABLE `usuario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `venta`
--

DROP TABLE IF EXISTS `venta`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `venta` (
  `nro_factura` int NOT NULL AUTO_INCREMENT,
  `forma_pago` varchar(100) NOT NULL,
  `fecha` datetime NOT NULL,
  `iva` double NOT NULL,
  `precio_cobrado` double NOT NULL,
  `dniCliente` int NOT NULL,
  `precio_neto` double DEFAULT NULL,
  `idUsuario` int NOT NULL,
  PRIMARY KEY (`nro_factura`),
  KEY `venta_cliente_FK` (`dniCliente`),
  KEY `venta_usuario_FK` (`idUsuario`),
  CONSTRAINT `venta_cliente_FK` FOREIGN KEY (`dniCliente`) REFERENCES `cliente` (`dni`),
  CONSTRAINT `venta_usuario_FK` FOREIGN KEY (`idUsuario`) REFERENCES `usuario` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `venta`
--

LOCK TABLES `venta` WRITE;
/*!40000 ALTER TABLE `venta` DISABLE KEYS */;
INSERT INTO `venta` VALUES (1,'transferencia','2025-10-27 00:00:00',21,300,46480032,247.93,1),(7,'Efectivo','2025-11-23 11:50:23',0,1041,46459401,1041,2);
/*!40000 ALTER TABLE `venta` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'kiosco'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-11-23 13:03:56

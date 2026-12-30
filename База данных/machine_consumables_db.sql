/*
 Navicat Premium Dump SQL

 Source Server         : Local
 Source Server Type    : MySQL
 Source Server Version : 80040 (8.0.40)
 Source Host           : localhost:3309
 Source Schema         : machine_consumables_db

 Target Server Type    : MySQL
 Target Server Version : 80040 (8.0.40)
 File Encoding         : 65001

 Date: 30/12/2026 18:39:24
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for categories
-- ----------------------------
DROP TABLE IF EXISTS `categories`;
CREATE TABLE `categories`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Название категории',
  `description` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_categories_name`(`name` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 3 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of categories
-- ----------------------------
INSERT INTO `categories` VALUES (1, 'Ремни', 'Приводные, транспортные и плоские ремни');
INSERT INTO `categories` VALUES (2, 'Подшипники', 'Шариковые, роликовые, корпусные узлы');

-- ----------------------------
-- Table structure for items
-- ----------------------------
DROP TABLE IF EXISTS `items`;
CREATE TABLE `items`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `category_id` int NOT NULL,
  `article` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT 'Заводской или внутренний артикул',
  `name` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Обозначение / размер (например, 3780x24x3)',
  `stock_qty` int NOT NULL DEFAULT 0 COMMENT 'Текущий остаток на складе',
  `min_stock_qty` int NOT NULL DEFAULT 1 COMMENT 'Неснижаемый остаток для подсветки',
  `specs` json NULL COMMENT 'Гибкие параметры: длина, ширина, толщина и т.д.',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_items_category`(`category_id` ASC) USING BTREE,
  INDEX `idx_items_article`(`article` ASC) USING BTREE,
  CONSTRAINT `fk_items_category` FOREIGN KEY (`category_id`) REFERENCES `categories` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 4 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of items
-- ----------------------------
INSERT INTO `items` VALUES (1, 1, 'ART-3780-24', '3780x24x3', 4, 2, '{\"width\": 24, \"length\": 3780, \"thickness\": 3}', '2026-12-30 17:51:36');
INSERT INTO `items` VALUES (2, 1, 'ART-3750-24', '3750x24x3', 2, 1, '{\"width\": 24, \"length\": 3750, \"thickness\": 3}', '2026-12-30 17:51:36');
INSERT INTO `items` VALUES (3, 2, '6204-2RS', 'Подшипник 6204-2RS', 10, 4, '{\"width\": 14, \"inner_d\": 20, \"outer_d\": 47}', '2026-12-30 17:51:36');

-- ----------------------------
-- Table structure for machine_positions
-- ----------------------------
DROP TABLE IF EXISTS `machine_positions`;
CREATE TABLE `machine_positions`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `machine_id` int NOT NULL,
  `section_name` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Название узла/секции',
  `required_qty` int NOT NULL DEFAULT 1 COMMENT 'Сколько штук ставится в узел',
  `note` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT 'Примечание (например: НЕ ИСПОЛЬЗУЕТСЯ)',
  `pos_x` float NULL DEFAULT NULL COMMENT 'Координата X на схеме (от 0.0 до 1.0)',
  `pos_y` float NULL DEFAULT NULL COMMENT 'Координата Y на схеме (от 0.0 до 1.0)',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_positions_machine`(`machine_id` ASC) USING BTREE,
  CONSTRAINT `fk_positions_machine` FOREIGN KEY (`machine_id`) REFERENCES `machines` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 2 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of machine_positions
-- ----------------------------
INSERT INTO `machine_positions` VALUES (1, 1, '2 секция, левая сторона, низ', 1, 'Основной протяжной ремень', 0.35, 0.6);

-- ----------------------------
-- Table structure for machines
-- ----------------------------
DROP TABLE IF EXISTS `machines`;
CREATE TABLE `machines`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Название станка (Versor, Diana и т.д.)',
  `inventory_number` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT 'Инвентарный номер',
  `scheme_image_path` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT 'Путь к картинке схемы в сетевой папке',
  `description` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_machines_name`(`name` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 2 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of machines
-- ----------------------------
INSERT INTO `machines` VALUES (1, 'Versor', 'INV-001', NULL, 'Фальцевально-склеивающая линия');

-- ----------------------------
-- Table structure for position_items
-- ----------------------------
DROP TABLE IF EXISTS `position_items`;
CREATE TABLE `position_items`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `position_id` int NOT NULL,
  `item_id` int NOT NULL,
  `is_primary` tinyint(1) NOT NULL DEFAULT 1 COMMENT '1 - штатный, 0 - проверенный аналог',
  `compatibility_note` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL COMMENT 'Примечание по установке аналога',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_position_item`(`position_id` ASC, `item_id` ASC) USING BTREE,
  INDEX `idx_pos_items_item`(`item_id` ASC) USING BTREE,
  CONSTRAINT `fk_pos_items_item` FOREIGN KEY (`item_id`) REFERENCES `items` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_pos_items_position` FOREIGN KEY (`position_id`) REFERENCES `machine_positions` (`id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 3 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of position_items
-- ----------------------------
INSERT INTO `position_items` VALUES (1, 1, 1, 1, 'Штатный ремень по паспорту');
INSERT INTO `position_items` VALUES (2, 1, 2, 0, 'Подходит при ослаблении натяжного ролика');

-- ----------------------------
-- Table structure for purchase_requests
-- ----------------------------
DROP TABLE IF EXISTS `purchase_requests`;
CREATE TABLE `purchase_requests`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `item_id` int NOT NULL,
  `requested_by_user_id` int NOT NULL COMMENT 'Кто добавил в заявку',
  `qty_requested` int NOT NULL DEFAULT 1,
  `status` enum('NEW','ORDERED','RECEIVED','CANCELLED') CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'NEW' COMMENT 'Статус закупки',
  `comment` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` datetime NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_purch_item`(`item_id` ASC) USING BTREE,
  INDEX `idx_purch_status`(`status` ASC) USING BTREE,
  INDEX `fk_purch_user`(`requested_by_user_id` ASC) USING BTREE,
  CONSTRAINT `fk_purch_item` FOREIGN KEY (`item_id`) REFERENCES `items` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_purch_user` FOREIGN KEY (`requested_by_user_id`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of purchase_requests
-- ----------------------------

-- ----------------------------
-- Table structure for repair_requests
-- ----------------------------
DROP TABLE IF EXISTS `repair_requests`;
CREATE TABLE `repair_requests`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `machine_id` int NOT NULL,
  `position_id` int NULL DEFAULT NULL COMMENT 'Конкретный узел (опционально)',
  `created_by_user_id` int NOT NULL COMMENT 'Кто создал заявку',
  `assigned_to_user_id` int NULL DEFAULT NULL COMMENT 'Ответственный механик',
  `priority` enum('LOW','MEDIUM','CRITICAL') CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'MEDIUM' COMMENT 'Срочность',
  `status` enum('NEW','IN_PROGRESS','WAITING_PARTS','DONE') CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'NEW' COMMENT 'Статус ремонта',
  `problem_description` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Описание неисправности',
  `work_done_note` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL COMMENT 'Отчет о выполненных работах',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `started_at` datetime NULL DEFAULT NULL COMMENT 'Время взятия в работу',
  `closed_at` datetime NULL DEFAULT NULL COMMENT 'Время завершения ремонта',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_repair_machine`(`machine_id` ASC) USING BTREE,
  INDEX `idx_repair_status`(`status` ASC) USING BTREE,
  INDEX `idx_repair_created_by`(`created_by_user_id` ASC) USING BTREE,
  INDEX `idx_repair_assigned_to`(`assigned_to_user_id` ASC) USING BTREE,
  INDEX `fk_repair_position`(`position_id` ASC) USING BTREE,
  CONSTRAINT `fk_repair_assignee` FOREIGN KEY (`assigned_to_user_id`) REFERENCES `users` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_repair_creator` FOREIGN KEY (`created_by_user_id`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_repair_machine` FOREIGN KEY (`machine_id`) REFERENCES `machines` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_repair_position` FOREIGN KEY (`position_id`) REFERENCES `machine_positions` (`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 2 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of repair_requests
-- ----------------------------
INSERT INTO `repair_requests` VALUES (1, 1, 1, 3, NULL, 'CRITICAL', 'NEW', 'Надрыв кромки ремня на 2 секции, требуется замена', NULL, '2026-12-30 17:51:36', NULL, NULL);

-- ----------------------------
-- Table structure for repair_used_items
-- ----------------------------
DROP TABLE IF EXISTS `repair_used_items`;
CREATE TABLE `repair_used_items`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `repair_id` int NOT NULL,
  `item_id` int NOT NULL,
  `qty` int NOT NULL DEFAULT 1,
  `transaction_id` int NULL DEFAULT NULL COMMENT 'Ссылка на проводку списания со склада',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_rep_items_repair`(`repair_id` ASC) USING BTREE,
  INDEX `fk_rep_items_item`(`item_id` ASC) USING BTREE,
  INDEX `fk_rep_items_trans`(`transaction_id` ASC) USING BTREE,
  CONSTRAINT `fk_rep_items_item` FOREIGN KEY (`item_id`) REFERENCES `items` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_rep_items_repair` FOREIGN KEY (`repair_id`) REFERENCES `repair_requests` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_rep_items_trans` FOREIGN KEY (`transaction_id`) REFERENCES `stock_transactions` (`id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of repair_used_items
-- ----------------------------

-- ----------------------------
-- Table structure for stock_transactions
-- ----------------------------
DROP TABLE IF EXISTS `stock_transactions`;
CREATE TABLE `stock_transactions`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `item_id` int NOT NULL,
  `user_id` int NOT NULL COMMENT 'Кто провел операцию',
  `machine_id` int NULL DEFAULT NULL COMMENT 'На какой станок списано (если расход)',
  `position_id` int NULL DEFAULT NULL COMMENT 'На какую секцию списано (если расход)',
  `type` enum('IN','OUT') CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'IN - Приход, OUT - Списание',
  `qty` int NOT NULL COMMENT 'Количество',
  `comment` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NULL DEFAULT NULL,
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_trans_item`(`item_id` ASC) USING BTREE,
  INDEX `idx_trans_user`(`user_id` ASC) USING BTREE,
  INDEX `idx_trans_machine`(`machine_id` ASC) USING BTREE,
  INDEX `idx_trans_date`(`created_at` ASC) USING BTREE,
  INDEX `fk_trans_position`(`position_id` ASC) USING BTREE,
  CONSTRAINT `fk_trans_item` FOREIGN KEY (`item_id`) REFERENCES `items` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_trans_machine` FOREIGN KEY (`machine_id`) REFERENCES `machines` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_trans_position` FOREIGN KEY (`position_id`) REFERENCES `machine_positions` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `fk_trans_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of stock_transactions
-- ----------------------------

-- ----------------------------
-- Table structure for users
-- ----------------------------
DROP TABLE IF EXISTS `users`;
CREATE TABLE `users`  (
  `id` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'ФИО сотрудника',
  `login` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'Логин или табельный номер',
  `password_hash` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL COMMENT 'SHA256 хэш пароля',
  `role` enum('ADMIN','MECHANIC','OPERATOR','SUPPLY') CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'OPERATOR' COMMENT 'Роль в системе',
  `is_active` tinyint(1) NOT NULL DEFAULT 1 COMMENT '1 - активен, 0 - уволен/заблокирован',
  `created_at` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `uk_users_login`(`login` ASC) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 4 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_unicode_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of users
-- ----------------------------
INSERT INTO `users` VALUES (1, 'Администратор Системы', 'admin', '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'ADMIN', 1, '2026-12-30 17:51:36');
INSERT INTO `users` VALUES (2, 'Иванов А.С. (Механик)', 'ivanov', '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'MECHANIC', 1, '2026-12-30 17:51:36');
INSERT INTO `users` VALUES (3, 'Петров В.И. (Оператор)', 'petrov', '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', 'OPERATOR', 1, '2026-12-30 17:51:36');

SET FOREIGN_KEY_CHECKS = 1;

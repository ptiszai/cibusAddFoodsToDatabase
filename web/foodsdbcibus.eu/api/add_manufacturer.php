<?php
session_start();
header('Content-Type: application/json');
require_once '../db.php';

if (!isset($_SESSION['user_id'])) {
    http_response_code(401);
    echo json_encode(['success' => false, 'error' => 'Bejelentkezés szükséges.']);
    exit();
}

if ($_SERVER["REQUEST_METHOD"] == "POST") {
    try {
        $db = DatabaseManager::getInstance()->getConnection();
        $sql = "INSERT INTO cgyarto (gyarnev, gyarcim, gyarURL, gyaradoszam, gyarengedelyszam, gyarFELIR, cusers_uid)
        VALUES (:gyarnev, :gyarcim, :gyarURL, :gyaradoszam, :gyarengedelyszam, :gyarFELIR, :cusers_uid)";
        $stmt = $db->prepare($sql);

        $stmt->bindParam(':gyarnev', $_POST['gyarnev']);
        $stmt->bindParam(':gyarcim', $_POST['gyarcim']);
        $stmt->bindParam(':gyarURL', $_POST['gyarURL']);
        $stmt->bindParam(':gyaradoszam', $_POST['gyaradoszam']);
        $stmt->bindParam(':gyarengedelyszam', $_POST['gyarengedelyszam']);
        $stmt->bindParam(':gyarFELIR', $_POST['gyarFELIR']);
        $stmt->bindParam(':cusers_uid', $_SESSION['user_id']);

        $stmt->execute();
        echo json_encode(['success' => true, 'message' => 'Manufacturer added.']);
    } catch (Exception $e) {
        http_response_code(500);
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
}
?>
<?php
header('Content-Type: application/json');
require_once '../db.php';

if (!isset($_GET['id'])) {
    http_response_code(400);
    echo json_encode(['error' => 'Manufacturer ID is required.']);
    exit();
}

try {
    $db = DatabaseManager::getInstance()->getConnection();
    $stmt = $db->prepare("SELECT * FROM cgyarto WHERE id = :id");
    $stmt->bindParam(':id', $_GET['id']);
    $stmt->execute();
    $manufacturer = $stmt->fetch(PDO::FETCH_ASSOC);
    if ($manufacturer) {
        echo json_encode($manufacturer);
    } else {
        http_response_code(404);
        echo json_encode(['error' => 'Manufacturer not found.']);
    }
} catch (Exception $e) {
    http_response_code(500);
    echo json_encode(['error' => $e->getMessage()]);
}
?>
<?php
header('Content-Type: application/json');
require_once '../db.php';

if (!isset($_GET['id'])) {
    http_response_code(400);
    echo json_encode(['error' => 'Product ID is required.']);
    exit();
}

$id = $_GET['id'];

try {
    $db = DatabaseManager::getInstance()->getConnection();

    $stmt = $db->prepare("SELECT * FROM ctermek WHERE id = :id");
    $stmt->bindParam(':id', $id);
    $stmt->execute();

    $product = $stmt->fetch(PDO::FETCH_ASSOC);

    if ($product) {
        echo json_encode($product);
    } else {
        http_response_code(404);
        echo json_encode(['error' => 'Product not found.']);
    }

} catch (Exception $e) {
    http_response_code(500);
    echo json_encode(['error' => $e->getMessage()]);
}
?>
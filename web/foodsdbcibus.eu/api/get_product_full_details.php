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

    $sql = "SELECT
    p.id, p.neve,
    osz.*,
    vit.*,
    kep.image_large,
    kep.image_small
    FROM ctermek p
    LEFT JOIN cosszetevok osz ON p.id = osz.ctermekid
    LEFT JOIN cvitaminasvany vit ON p.id = vit.ctermekid
    LEFT JOIN ckepek kep ON p.id = kep.ctermekid
    WHERE p.id = :id";

    $stmt = $db->prepare($sql);
    $stmt->bindParam(':id', $id, PDO::PARAM_INT);
    $stmt->execute();

    $details = $stmt->fetch(PDO::FETCH_ASSOC);

    if ($details) {
        echo json_encode($details);
    } else {
        // alapértelmezett struktúra termék nevével
        $stmt = $db->prepare("SELECT id, neve FROM ctermek WHERE id = :id");
        $stmt->bindParam(':id', $id, PDO::PARAM_INT);
        $stmt->execute();
        $product = $stmt->fetch(PDO::FETCH_ASSOC);
        if ($product) {
            echo json_encode(['id' => $product['id'], 'neve' => $product['neve']]);
        } else {
            http_response_code(404);
            echo json_encode(['error' => 'Product not found.']);
        }
    }

} catch (Exception $e) {
    http_response_code(500);
    echo json_encode(['error' => 'Database error: ' . $e->getMessage()]);
}
?>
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
    if (!isset($_POST['id']) || empty($_POST['id'])) {
        http_response_code(400);
        echo json_encode(['success' => false, 'error' => 'Product ID is missing.']);
        exit();
    }
    
    $product_id = $_POST['id'];

    try {
        $db = DatabaseManager::getInstance()->getConnection();

        if ($_SESSION['user_level'] != 2) {
            $permStmt = $db->prepare("SELECT cusers_uid FROM ctermek WHERE id = :id");
            $permStmt->bindParam(':id', $product_id, PDO::PARAM_INT);
            $permStmt->execute();
            $owner_id = $permStmt->fetchColumn();

            if ($owner_id != $_SESSION['user_id']) {
                http_response_code(403);
                echo json_encode(['success' => false, 'error' => 'Nincs jogosultsága ennek a tételnek a törléséhez.']);
                exit();
            }
        }
        
        $db->beginTransaction();

        // Képfájlok törlése
        $imgStmt = $db->prepare("SELECT image_large, image_small FROM ckepek WHERE ctermekid = :ctermekid");
        $imgStmt->execute([':ctermekid' => $product_id]);
        $images = $imgStmt->fetch(PDO::FETCH_ASSOC);

        if ($images) {
            $uploadDir = '/home/cibus/images/';
            if (!is_dir($uploadDir)) {
                $uploadDir = '../images/';
            }
            if ($images['image_large'] && $images['image_large'] !== 'nincs' && file_exists($uploadDir . $images['image_large'])) {
                unlink($uploadDir . $images['image_large']);
            }
            if ($images['image_small'] && $images['image_small'] !== 'nincs' && file_exists($uploadDir . $images['image_small'])) {
                unlink($uploadDir . $images['image_small']);
            }
        }

        // Termék törlése
        $stmt = $db->prepare("DELETE FROM ctermek WHERE id = :id");
        $stmt->bindParam(':id', $product_id);
        $stmt->execute();
        
        $db->commit();
        
        echo json_encode(['success' => true, 'message' => 'Product deleted.']);
    } catch (Exception $e) {
        if($db->inTransaction()) {
            $db->rollBack();
        }
        http_response_code(500);
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
}
?>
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
        echo json_encode(['success' => false, 'error' => 'Distributor ID is missing.']);
        exit();
    }
    
    $distributor_id = $_POST['id'];

    try {
        $db = DatabaseManager::getInstance()->getConnection();

        if ($_SESSION['user_level'] != 2) {
            $permStmt = $db->prepare("SELECT cusers_uid FROM cforgalmazo WHERE id = :id");
            $permStmt->bindParam(':id', $distributor_id, PDO::PARAM_INT);
            $permStmt->execute();
            $owner = $permStmt->fetchColumn();

            if ($owner != $_SESSION['user_id']) {
                http_response_code(403);
                echo json_encode(['success' => false, 'error' => 'Nincs jogosultsága ennek a tételnek a törléséhez.']);
                exit();
            }
        }

        // Van-e termék hozzá
        $checkStmt = $db->prepare("SELECT COUNT(*) FROM ctermek WHERE cforgalmazoid = :id");
        $checkStmt->bindParam(':id', $distributor_id);
        $checkStmt->execute();
        $product_count = $checkStmt->fetchColumn();

        if ($product_count > 0) {
            http_response_code(409); // Ütközés
            echo json_encode(['success' => false, 'error' => "A forgalmazó nem törölhető, mert {$product_count} termékhez van hozzárendelve."]);
            exit();
        }

        // Törlés ha nincs hozzá termék
        $stmt = $db->prepare("DELETE FROM cforgalmazo WHERE id = :id");
        $stmt->bindParam(':id', $distributor_id);
        $stmt->execute();
        echo json_encode(['success' => true, 'message' => 'Distributor deleted.']);
        
    } catch (Exception $e) {
        http_response_code(500);
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
}
?>
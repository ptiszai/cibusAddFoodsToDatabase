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
    if (!isset($_POST['manufacturer_id']) || empty($_POST['manufacturer_id'])) {
        http_response_code(400);
        echo json_encode(['success' => false, 'error' => 'Manufacturer ID is missing.']);
        exit();
    }

    $manufacturer_id = $_POST['manufacturer_id'];
    
    try {
        $db = DatabaseManager::getInstance()->getConnection();

        if ($_SESSION['user_level'] != 2) {
            $permStmt = $db->prepare("SELECT cusers_uid FROM cgyarto WHERE id = :id");
            $permStmt->bindParam(':id', $manufacturer_id, PDO::PARAM_INT);
            $permStmt->execute();
            $owner_id = $permStmt->fetchColumn();

            if ($owner_id != $_SESSION['user_id']) {
                http_response_code(403);
                echo json_encode(['success' => false, 'error' => 'Nincs jogosultsága ennek a tételnek a módosításához.']);
                exit();
            }
        }
        
        $sql = "UPDATE cgyarto SET
        gyarnev = :gyarnev,
        gyarcim = :gyarcim,
        gyarURL = :gyarURL,
        gyaradoszam = :gyaradoszam,
        gyarengedelyszam = :gyarengedelyszam,
        gyarFELIR = :gyarFELIR
        WHERE id = :manufacturer_id";
        $stmt = $db->prepare($sql);

        $stmt->bindParam(':manufacturer_id', $manufacturer_id);
        $stmt->bindParam(':gyarnev', $_POST['gyarnev']);
        $stmt->bindParam(':gyarcim', $_POST['gyarcim']);
        $stmt->bindParam(':gyarURL', $_POST['gyarURL']);
        $stmt->bindParam(':gyaradoszam', $_POST['gyaradoszam']);
        $stmt->bindParam(':gyarengedelyszam', $_POST['gyarengedelyszam']);
        $stmt->bindParam(':gyarFELIR', $_POST['gyarFELIR']);

        $stmt->execute();
        echo json_encode(['success' => true, 'message' => 'Manufacturer updated.']);
    } catch (Exception $e) {
        http_response_code(500);
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
}
?>
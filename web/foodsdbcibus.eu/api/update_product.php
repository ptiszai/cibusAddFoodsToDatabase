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

    if (!isset($_POST['ctermekid']) || empty($_POST['ctermekid'])) {
        http_response_code(400);
        echo json_encode(['success' => false, 'error' => 'Product ID (ctermekid) is missing.']);
        exit();
    }

    $product_id = $_POST['ctermekid'];

    try {
        $db = DatabaseManager::getInstance()->getConnection();

        if ($_SESSION['user_level'] != 2) { 
            $permStmt = $db->prepare("SELECT cusers_uid FROM ctermek WHERE id = :id");
            $permStmt->bindParam(':id', $product_id, PDO::PARAM_INT);
            $permStmt->execute();
            $owner_id = $permStmt->fetchColumn();

            if ($owner_id != $_SESSION['user_id']) {
                http_response_code(403); 
                echo json_encode(['success' => false, 'error' => 'Nincs jogosultsága ennek a tételnek a módosításához.']);
                exit();
            }
        }

        $sql = "UPDATE ctermek SET
        neve = :neve,
        neveShort = :neveShort,
        mennyiseg = :mennyiseg,
        cegysegekid = :cegysegekid,
        cforgalmazoid = :cforgalmazoid,
        cgyartoid = :cgyartoid,
        ckategoriaid = :ckategoriaid,
        forraslink = :forraslink
            WHERE id = :ctermekid";

        $stmt = $db->prepare($sql);

        // Összes paraméter csatolása
        $stmt->bindParam(':ctermekid', $product_id);
        $stmt->bindParam(':neve', $_POST['neve']);
        $stmt->bindParam(':neveShort', $_POST['neveShort']);
        $stmt->bindParam(':mennyiseg', $_POST['mennyiseg']);
        $stmt->bindParam(':cegysegekid', $_POST['cegysegekid']);
        $stmt->bindParam(':cforgalmazoid', $_POST['cforgalmazoid']);
        $stmt->bindParam(':cgyartoid', $_POST['cgyartoid']);
        $stmt->bindParam(':ckategoriaid', $_POST['ckategoriaid']);
        $stmt->bindParam(':forraslink', $_POST['forraslink']);

        $stmt->execute();

        echo json_encode(['success' => true, 'message' => 'Product updated successfully.']);

    } catch (Exception $e) {
        http_response_code(500);
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
}
?>
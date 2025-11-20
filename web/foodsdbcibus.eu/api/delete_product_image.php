<?php
session_start();
header('Content-Type: application/json');
require_once '../db.php';

// Autentikáció
if (!isset($_SESSION['user_id'])) {
    http_response_code(401);
    echo json_encode(['success' => false, 'error' => 'Bejelentkezés szükséges.']);
    exit();
}
if ($_SERVER["REQUEST_METHOD"] != "POST") {
    http_response_code(405);
    echo json_encode(['success' => false, 'error' => 'Method Not Allowed']);
    exit();
}
if (!isset($_POST['ctermekid']) || empty($_POST['ctermekid'])) {
    http_response_code(400);
    echo json_encode(['success' => false, 'error' => 'Hiányzó termékazonosító.']);
    exit();
}

$ctermekid = $_POST['ctermekid'];

// Jogosultság ellenőrzés
try {
    $db = DatabaseManager::getInstance()->getConnection();
    if ($_SESSION['user_level'] != 2) {
        $permStmt = $db->prepare("SELECT cusers_uid FROM ctermek WHERE id = :id");
        $permStmt->bindParam(':id', $ctermekid, PDO::PARAM_INT);
        $permStmt->execute();
        $owner_id = $permStmt->fetchColumn();

        if ($owner_id != $_SESSION['user_id']) {
            http_response_code(403);
            echo json_encode(['success' => false, 'error' => 'Nincs jogosultsága ehhez a művelethez.']);
            exit();
        }
    }

    $db->beginTransaction();

    // Fájl törlés
    $imgStmt = $db->prepare("SELECT image_large, image_small FROM ckepek WHERE ctermekid = :ctermekid");
    $imgStmt->execute([':ctermekid' => $ctermekid]);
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

    // DB Update
    $deleteKepStmt = $db->prepare("DELETE FROM ckepek WHERE ctermekid = :ctermekid");
    $deleteKepStmt->execute([':ctermekid' => $ctermekid]);

    $updateTermekStmt = $db->prepare("UPDATE ctermek SET cisImage = 0 WHERE id = :ctermekid");
    $updateTermekStmt->execute([':ctermekid' => $ctermekid]);

    $db->commit();

    echo json_encode(['success' => true, 'message' => 'Kép sikeresen törölve.']);

} catch (Exception $e) {
    if ($db->inTransaction()) {
        $db->rollBack();
    }
    http_response_code(500);
    echo json_encode(['success' => false, 'error' => $e->getMessage()]);
}
?>
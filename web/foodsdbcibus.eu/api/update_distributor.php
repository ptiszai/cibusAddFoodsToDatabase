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
    if (!isset($_POST['distributor_id']) || empty($_POST['distributor_id'])) {
        http_response_code(400);
        echo json_encode(['success' => false, 'error' => 'Distributor ID is missing.']);
        exit();
    }

    $distributor_id = $_POST['distributor_id'];

    try {
        $db = DatabaseManager::getInstance()->getConnection();

        if ($_SESSION['user_level'] != 2) { 
            $permStmt = $db->prepare("SELECT cusers_uid FROM cforgalmazo WHERE id = :id");
            $permStmt->bindParam(':id', $distributor_id, PDO::PARAM_INT);
            $permStmt->execute();
            $owner_id = $permStmt->fetchColumn();

            if ($owner_id != $_SESSION['user_id']) {
                http_response_code(403); 
                echo json_encode(['success' => false, 'error' => 'Nincs jogosultsága ennek a tételnek a módosításához.']);
                exit();
            }
        }

        $sql = "UPDATE cforgalmazo SET
            fornev = :fornev,
            forshortname = :forshortname,
            forcim = :forcim,
            forURL = :forURL,
            foradoszam = :foradoszam
            WHERE id = :distributor_id";
        $stmt = $db->prepare($sql);

        $stmt->bindParam(':distributor_id', $distributor_id);
        $stmt->bindParam(':fornev', $_POST['fornev']);
        $stmt->bindParam(':forshortname', $_POST['forshortname']);
        $stmt->bindParam(':forcim', $_POST['forcim']);
        $stmt->bindParam(':forURL', $_POST['forURL']);
        $stmt->bindParam(':foradoszam', $_POST['foradoszam']);

        $stmt->execute();
        echo json_encode(['success' => true, 'message' => 'Distributor updated.']);
    } catch (Exception $e) {
        http_response_code(500);
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
}
?>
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
        $sql = "INSERT INTO cforgalmazo (fornev, forshortname, forcim, forURL, foradoszam, cusers_uid)
        VALUES (:fornev, :forshortname, :forcim, :forURL, :foradoszam, :cusers_uid)";
        $stmt = $db->prepare($sql);

        $stmt->bindParam(':fornev', $_POST['fornev']);
        $stmt->bindParam(':forshortname', $_POST['forshortname']);
        $stmt->bindParam(':forcim', $_POST['forcim']);
        $stmt->bindParam(':forURL', $_POST['forURL']);
        $stmt->bindParam(':foradoszam', $_POST['foradoszam']);
        $stmt->bindParam(':cusers_uid', $_SESSION['user_id']);

        $stmt->execute();
        echo json_encode(['success' => true, 'message' => 'Distributor added.']);
    } catch (Exception $e) {
        http_response_code(500);
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
}
?>
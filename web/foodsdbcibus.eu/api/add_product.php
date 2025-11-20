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

        $fields = ['neve', 'cusers_uid'];
        $placeholders = [':neve', ':cusers_uid'];
        $values = [
            ':neve' => $_POST['neve'],
            ':cusers_uid' => $_SESSION['user_id']
        ];

        $optional_fields = ['neveShort', 'mennyiseg', 'cegysegekid', 'cforgalmazoid', 'cgyartoid', 'ckategoriaid', 'forraslink'];
        foreach ($optional_fields as $field) {
            if (isset($_POST[$field]) && $_POST[$field] !== '') {
                $fields[] = $field;
                $placeholders[] = ':' . $field;
                $values[':' . $field] = $_POST[$field];
            }
        }

        $sql = "INSERT INTO ctermek (" . implode(', ', $fields) . ") VALUES (" . implode(', ', $placeholders) . ")";
        $stmt = $db->prepare($sql);
        $stmt->execute($values);
        
        $lastId = $db->lastInsertId();
        echo json_encode(['success' => true, 'message' => 'Product added successfully.', 'id' => $lastId]);

    } catch (Exception $e) {
        http_response_code(500);
        echo json_encode(['success' => false, 'error' => $e->getMessage()]);
    }
} else {
    // Nem POST
    http_response_code(405);
    echo json_encode(['success' => false, 'error' => 'Method Not Allowed']);
}
?>
<?php
header('Content-Type: application/json');
require_once '../db.php';

$allowed_sort_columns = [
    'id_asc' => 'id ASC',
    'id_desc' => 'id DESC',
    'egyneve_asc' => 'egyneve ASC',
    'egyneve_desc' => 'egyneve DESC',
];
$sort_order = 'id ASC'; // alap rendezés
if (isset($_GET['sort']) && array_key_exists($_GET['sort'], $allowed_sort_columns)) {
    $sort_order = $allowed_sort_columns[$_GET['sort']];
}

try {
    $db = DatabaseManager::getInstance()->getConnection();
    $stmt = $db->query("SELECT id, egyneve, leiras FROM cegysegek ORDER BY $sort_order");
    $results = $stmt->fetchAll(PDO::FETCH_ASSOC);
    echo json_encode($results);
} catch (Exception $e) {
    http_response_code(500);
    echo json_encode(['error' => $e->getMessage()]);
}
?>
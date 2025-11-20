<?php
header('Content-Type: application/json');
require_once '../db.php';

$allowed_sort_columns = [
    'id_asc' => 'id ASC',
    'id_desc' => 'id DESC',
    'gyarnev_asc' => 'gyarnev ASC',
    'gyarnev_desc' => 'gyarnev DESC',
    'gyarcim_asc' => 'gyarcim ASC',
    'gyarcim_desc' => 'gyarcim DESC',
    'gyarURL_asc' => 'gyarURL ASC',
    'gyarURL_desc' => 'gyarURL DESC',
    'gyaradoszam_asc' => 'gyaradoszam ASC',
    'gyaradoszam_desc' => 'gyaradoszam DESC',
    'gyarengedelyszam_asc' => 'gyarengedelyszam ASC',
    'gyarengedelyszam_desc' => 'gyarengedelyszam DESC',
    'gyarFELIR_asc' => 'gyarFELIR ASC',
    'gyarFELIR_desc' => 'gyarFELIR DESC',
];
$sort_order = 'id ASC'; // alap rendezés
if (isset($_GET['sort']) && array_key_exists($_GET['sort'], $allowed_sort_columns)) {
    $sort_order = $allowed_sort_columns[$_GET['sort']];
}

try {
    $db = DatabaseManager::getInstance()->getConnection();
    $stmt = $db->query("SELECT id, gyarnev, gyarcim, gyarURL, gyaradoszam, gyarengedelyszam, gyarFELIR, cusers_uid FROM cgyarto ORDER BY $sort_order");
    $results = $stmt->fetchAll(PDO::FETCH_ASSOC);
    echo json_encode($results);
} catch (Exception $e) {
    http_response_code(500);
    echo json_encode(['error' => $e->getMessage()]);
}
?>
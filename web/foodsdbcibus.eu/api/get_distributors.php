<?php
header('Content-Type: application/json');
require_once '../db.php';

$allowed_sort_columns = [
    'id_asc' => 'id ASC',
    'id_desc' => 'id DESC',
    'fornev_asc' => 'fornev ASC',
    'fornev_desc' => 'fornev DESC',
    'forcim_asc' => 'forcim ASC',
    'forcim_desc' => 'forcim DESC',
    'forshortname_asc' => 'forshortname ASC',
    'forshortname_desc' => 'forshortname DESC',
    'forURL_asc' => 'forURL ASC',
    'forURL_desc' => 'forURL DESC',
    'foradoszam_asc' => 'foradoszam ASC',
    'foradoszam_desc' => 'foradoszam DESC',
];
$sort_order = 'id ASC'; // alap rendezés
if (isset($_GET['sort']) && array_key_exists($_GET['sort'], $allowed_sort_columns)) {
    $sort_order = $allowed_sort_columns[$_GET['sort']];
}

try {
    $db = DatabaseManager::getInstance()->getConnection();
    $stmt = $db->query("SELECT id, fornev, forshortname, forcim, forURL, foradoszam, cusers_uid FROM cforgalmazo ORDER BY $sort_order");
    $results = $stmt->fetchAll(PDO::FETCH_ASSOC);
    echo json_encode($results);
} catch (Exception $e) {
    http_response_code(500);
    echo json_encode(['error' => $e->getMessage()]);
}
?>
<?php
header('Content-Type: application/json');
require_once '../db.php';

$allowed_sort_columns = [
    'id_asc' => 'p.id ASC',
    'id_desc' => 'p.id DESC',
    'neve_asc' => 'p.neve ASC',
    'neve_desc' => 'p.neve DESC',
    'kategoria_asc' => 'k.katneve ASC',
    'kategoria_desc' => 'k.katneve DESC',
    'gyarto_asc' => 'g.gyarnev ASC',
    'gyarto_desc' => 'g.gyarnev DESC',
    'mennyiseg_asc' => 'p.mennyiseg ASC',
    'mennyiseg_desc' => 'p.mennyiseg DESC',
    'egyseg_asc' => 'e.egyneve ASC',
    'egyseg_desc' => 'e.egyneve DESC',
    'neveShort_asc' => 'p.neveShort ASC',
    'neveShort_desc' => 'p.neveShort DESC',
    'forgalmazo_asc' => 'f.fornev ASC',
    'forgalmazo_desc' => 'f.fornev DESC',
];
$sort_order = 'p.id ASC'; // alap rendezés
if (isset($_GET['sort']) && array_key_exists($_GET['sort'], $allowed_sort_columns)) {
    $sort_order = $allowed_sort_columns[$_GET['sort']];
}

try {
    $db = DatabaseManager::getInstance()->getConnection();
    $sql = "SELECT p.id, p.neve, p.mennyiseg, e.egyneve AS egyseg, p.neveShort AS rovid_nev, f.fornev AS forgalmazo, g.gyarnev AS gyarto, k.katneve AS kategoria, p.forraslink, p.cusers_uid, img.image_small
    FROM ctermek AS p
    LEFT JOIN cgyarto AS g ON p.cgyartoid = g.id
    LEFT JOIN ckategoria AS k ON p.ckategoriaid = k.id
    LEFT JOIN cforgalmazo AS f ON p.cforgalmazoid = f.id
    LEFT JOIN cegysegek AS e ON p.cegysegekid = e.id
    LEFT JOIN ckepek AS img ON p.id = img.ctermekid
    ORDER BY $sort_order";
    $stmt = $db->query($sql);
    $results = $stmt->fetchAll(PDO::FETCH_ASSOC);
    echo json_encode($results);
} catch (Exception $e) {
    http_response_code(500);
    echo json_encode(['error' => $e->getMessage()]);
}
?>
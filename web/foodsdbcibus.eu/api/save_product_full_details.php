<?php
session_start();
header('Content-Type: application/json');
require_once '../db.php';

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
    echo json_encode(['success' => false, 'error' => 'Product ID (ctermekid) is missing.']);
    exit();
}

function sanitize_placeholder_name($field_name)
{
    return str_replace(['í', 'μ'], ['i', 'u'], $field_name);
}


$db = DatabaseManager::getInstance()->getConnection();
$ctermekid = $_POST['ctermekid'];

if ($_SESSION['user_level'] != 2) {
    $permStmt = $db->prepare("SELECT cusers_uid FROM ctermek WHERE id = :id");
    $permStmt->bindParam(':id', $ctermekid, PDO::PARAM_INT);
    $permStmt->execute();
    $owner_id = $permStmt->fetchColumn();

    if ($owner_id != $_SESSION['user_id']) {
        http_response_code(403);
        echo json_encode(['success' => false, 'error' => 'Nincs jogosultsága ennek a terméknek a részleteit módosítani.']);
        exit();
    }
}

$db->beginTransaction();

try {

    $required_nutrition_fields = ['osszetevokbazis', 'energia_kJ', 'energia_kcal', 'zsir_g', 'telitett_zsirsav_g', 'szenhidrat_g', 'cukrok_g', 'feherje_g', 'so_g'];
    $nutrition_data_submitted = [];
    foreach ($required_nutrition_fields as $field) {
        if (isset($_POST[$field]) && $_POST[$field] !== '') {
            $nutrition_data_submitted[] = $field;
        }
    }

    $should_process_nutrition = true;
    if (count($nutrition_data_submitted) > 0 && count($nutrition_data_submitted) < count($required_nutrition_fields)) {
        // Nem minden kötelező adat lett megadva
        http_response_code(400);
        echo json_encode(['success' => false, 'error' => 'A Tápérték lapon minden csillaggal jelölt mezőt ki kell tölteni, vagy mindet üresen kell hagyni.']);
        exit();
    } elseif (count($nutrition_data_submitted) === 0) {
        // Minden üres, kihagyás
        $should_process_nutrition = false;
    }

    // UPSERT cosszetevok
    $stmt = $db->prepare("SELECT id FROM cosszetevok WHERE ctermekid = :ctermekid");
    $stmt->execute([':ctermekid' => $ctermekid]);
    $exists = $stmt->fetch();

    $osszetevok_fields = ['ossznev', 'osszetevokbazis', 'energia_kJ', 'energia_kcal', 'zsir_g', 'telitett_zsirsav_g', 'egyszeresen_telitetlen_zsirsav_g', 'tobbszorosen_telitetlen_zsirsav_g', 'szenhidrat_g', 'cukrok_g', 'poliolok_g', 'kemenyíto_g', 'rost_g', 'feherje_g', 'so_g', 'osszetevoktext', 'allergia'];

    if ($exists) {
        $sql_parts = [];
        foreach ($osszetevok_fields as $field) {
            $placeholder = sanitize_placeholder_name($field);
            $sql_parts[] = "$field = :$placeholder";
        }
        $sql = "UPDATE cosszetevok SET " . implode(', ', $sql_parts) . " WHERE ctermekid = :ctermekid";
    } else {
        $placeholders = [];
        foreach ($osszetevok_fields as $field) {
            $placeholders[] = ':' . sanitize_placeholder_name($field);
        }
        $sql = "INSERT INTO cosszetevok (ctermekid, " . implode(', ', $osszetevok_fields) . ") VALUES (:ctermekid, " . implode(', ', $placeholders) . ")";
    }

    $stmt = $db->prepare($sql);
    $stmt->bindValue(':ctermekid', $ctermekid);
    foreach ($osszetevok_fields as $field) {
        $value = isset($_POST[$field]) ? $_POST[$field] : null;

        if ($field === 'ossznev' && empty($value)) {
            $value = isset($_POST['neve']) ? $_POST['neve'] : 'Nincs megadva';
        }

        if (!$should_process_nutrition) {
            $not_null_fields = ['osszetevokbazis', 'energia_kJ', 'energia_kcal', 'zsir_g', 'telitett_zsirsav_g', 'szenhidrat_g', 'cukrok_g', 'feherje_g', 'so_g'];
            if (in_array($field, $not_null_fields)) {
                $value = '0';
            }
        }

        $placeholder = sanitize_placeholder_name($field);

        if ($value === '') {
            $value = null;
        }

        if ($field === 'allergia') {
            // int
            $stmt->bindValue(":$placeholder", ($value !== null) ? (int) $value : null, PDO::PARAM_INT);
        } else {
            $stmt->bindValue(":$placeholder", $value);
        }
    }
    $stmt->execute();


    // UPSERT cvitaminasvany
    $stmt = $db->prepare("SELECT id FROM cvitaminasvany WHERE ctermekid = :ctermekid");
    $stmt->execute([':ctermekid' => $ctermekid]);
    $exists = $stmt->fetch();

    $vitamin_fields = ['vitnev', 'A_vitamin_μg', 'D_vitamin_μg', 'E_vitamin_mg', 'K_vitamin_μg', 'C_vitamin_mg', 'Tiamin_mg', 'Riboflavin_mg', 'Niacin_mg', 'B6_vitamin_mg', 'Folsav_μg', 'B12_vitamin_μg', 'Biotin_μg', 'Pantotensav_mg', 'Kalium_mg', 'Klorid_mg', 'Kalcium_mg', 'Foszfor_mg', 'Magnezium_mg', 'Vas_mg', 'Cink_mg', 'Rez_mg', 'Mangan_mg', 'Fluor_mg', 'Szelen_μg', 'Krom_μg', 'Molibden_μg', 'Jod_μg'];

    if ($exists) {
        $sql_parts = [];
        foreach ($vitamin_fields as $field) {
            $placeholder = sanitize_placeholder_name($field);
            $sql_parts[] = "$field = :$placeholder";
        }
        $sql = "UPDATE cvitaminasvany SET " . implode(', ', $sql_parts) . " WHERE ctermekid = :ctermekid";
    } else {
        $placeholders = [];
        foreach ($vitamin_fields as $field) {
            $placeholders[] = ':' . sanitize_placeholder_name($field);
        }
        $sql = "INSERT INTO cvitaminasvany (ctermekid, " . implode(', ', $vitamin_fields) . ") VALUES (:ctermekid, " . implode(', ', $placeholders) . ")";
    }

    $stmt = $db->prepare($sql);
    $stmt->bindValue(':ctermekid', $ctermekid);
    foreach ($vitamin_fields as $field) {
        $value = isset($_POST[$field]) ? $_POST[$field] : null;

        if ($field === 'vitnev' && empty($value)) {
            $value = isset($_POST['neve']) ? $_POST['neve'] : 'Nincs megadva';
        }

        if ($value === '') {
            $value = null;
        }

        $placeholder = sanitize_placeholder_name($field);
        $stmt->bindValue(":$placeholder", $value);
    }
    $stmt->execute();


    $db->commit();
    echo json_encode(['success' => true, 'message' => 'Product details saved successfully.']);

} catch (Exception $e) {
    $db->rollBack();
    http_response_code(500);
    echo json_encode(['success' => false, 'error' => $e->getMessage()]);
}
?>
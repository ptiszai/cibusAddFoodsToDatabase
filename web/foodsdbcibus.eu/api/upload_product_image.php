<?php
session_start();
header('Content-Type: application/json');
require_once '../db.php';

function resize_image($source_path, $dest_path, $width, $height) {
    if (!function_exists('getimagesize')) {
        throw new Exception("A GD kiterjesztés vagy a getimagesize függvény nem elérhető.");
    }
    
    $image_info = @getimagesize($source_path);
    if (!$image_info) {
        throw new Exception("Nem sikerült a képfájl adatait beolvasni (getimagesize).");
    }
    
    list($source_width, $source_height, $source_type) = $image_info;
    
    $source_image = null;
    
    $type_name = 'Ismeretlen';
    switch ($source_type) {
        case IMAGETYPE_JPEG: $type_name = 'JPEG'; break;
        case IMAGETYPE_PNG: $type_name = 'PNG'; break;
        case IMAGETYPE_WEBP: $type_name = 'WEBP'; break;
        default: $type_name = 'Egyéb (' . $source_type . ')'; break;
    }

    switch ($source_type) {
        case IMAGETYPE_JPEG:
            if (function_exists('imagecreatefromjpeg')) {
                $source_image = @imagecreatefromjpeg($source_path);
            } else {
                throw new Exception("A fájl típusa JPEG, de a szerver nem támogatja (hiányzó imagecreatefromjpeg).");
            }
            break;
        case IMAGETYPE_PNG:
            if (function_exists('imagecreatefrompng')) {
                $source_image = @imagecreatefrompng($source_path);
            } else {
                throw new Exception("A fájl típusa PNG, de a szerver nem támogatja (hiányzó imagecreatefrompng).");
            }
            break;
        case IMAGETYPE_WEBP:
            if (function_exists('imagecreatefromwebp')) {
                $source_image = @imagecreatefromwebp($source_path);
            } else {
                throw new Exception("A fájl típusa WEBP, de a szerver nem támogatja (hiányzó imagecreatefromwebp).");
            }
            break;
        default:
            throw new Exception("Nem támogatott képtípus: " . $type_name);
    }

    if (!$source_image) {
        $error = error_get_last();
        throw new Exception("Nem sikerült a forráskép betöltése ($type_name). " . ($error['message'] ?? ''));
    }

    $dest_image = imagecreatetruecolor($width, $height);
    if (!$dest_image) {
        throw new Exception("Nem sikerült a célkép létrehozása (imagecreatetruecolor).");
    }
    
    $white = imagecolorallocate($dest_image, 255, 255, 255);
    imagefill($dest_image, 0, 0, $white);

    if (!imagecopyresampled($dest_image, $source_image, 0, 0, 0, 0, $width, $height, $source_width, $source_height)) {
        throw new Exception("Hiba az átméretezés során (imagecopyresampled).");
    }

    // Mentés jpegként
    $success = @imagejpeg($dest_image, $dest_path, 90);

    imagedestroy($source_image);
    imagedestroy($dest_image);
    
    if (!$success) {
        $error = error_get_last();
        throw new Exception("Nem sikerült a kép mentése ide: $dest_path. " . ($error['message'] ?? ''));
    }
    
    return true;
}

try {
    // Autentikáció
    if (!isset($_SESSION['user_id'])) {
        throw new Exception('Bejelentkezés szükséges.', 401);
    }
    if ($_SERVER["REQUEST_METHOD"] != "POST") {
        throw new Exception('Method Not Allowed', 405);
    }
    if (!isset($_POST['ctermekid']) || empty($_POST['ctermekid']) || !isset($_FILES['product_image'])) {
        throw new Exception('Hiányzó termékazonosító vagy képfájl.', 400);
    }

    $ctermekid = $_POST['ctermekid'];
    $imageFile = $_FILES['product_image'];

    // Fájl validálás
    if ($imageFile['error'] !== UPLOAD_ERR_OK) {
        throw new Exception('Hiba a fájl feltöltése közben. Kód: ' . $imageFile['error'], 400);
    }

    $image_info = @getimagesize($imageFile['tmp_name']);
    if (!$image_info) {
        throw new Exception('Érvénytelen képfájl (nem sikerült azonosítani).', 400);
    }
    
    $allowed_mime_types = ['image/jpeg', 'image/png', 'image/webp'];
    if (!in_array($image_info['mime'], $allowed_mime_types)) {
        throw new Exception('Érvénytelen fájltípus (' . $image_info['mime'] . '). Csak JPG, PNG vagy WEBP engedélyezett.', 400);
    }

    // Jogosultság ellenőrzés
    $db = DatabaseManager::getInstance()->getConnection();
    if ($_SESSION['user_level'] != 2) {
        $permStmt = $db->prepare("SELECT cusers_uid FROM ctermek WHERE id = :id");
        $permStmt->bindParam(':id', $ctermekid, PDO::PARAM_INT);
        $permStmt->execute();
        $owner_id = $permStmt->fetchColumn();

        if ($owner_id != $_SESSION['user_id']) {
            throw new Exception('Nincs jogosultsága ehhez a művelethez.', 403);
        }
    }

    // Mindig jpg
    $ext = 'jpg';
    
    $uploadDir = '/home/cibus/images/';
    if (!is_dir($uploadDir)) {
        $uploadDir = '../images/';
    }
    
    // A célmappa létezik és írható?
    if (!file_exists($uploadDir)) {
        if (!mkdir($uploadDir, 0777, true)) {
             throw new Exception('A feltöltési könyvtár nem hozható létre: ' . $uploadDir, 500);
        }
    }
    if (!is_writable($uploadDir)) {
         throw new Exception('A feltöltési könyvtár nem írható: ' . $uploadDir, 500);
    }

    $baseName = "tr" . $ctermekid;
    $largeFileName = $baseName . "_large." . $ext;
    $smallFileName = $baseName . "_small." . $ext;
    $largePath = $uploadDir . $largeFileName;
    $smallPath = $uploadDir . $smallFileName;

    foreach(['jpg', 'jpeg', 'png', 'webp'] as $old_ext) {
        if(file_exists($uploadDir . $baseName . "_large." . $old_ext)) unlink($uploadDir . $baseName . "_large." . $old_ext);
        if(file_exists($uploadDir . $baseName . "_small." . $old_ext)) unlink($uploadDir . $baseName . "_small." . $old_ext);
    }
    
    // Kép átméretezés
    resize_image($imageFile['tmp_name'], $largePath, 400, 400);
    resize_image($imageFile['tmp_name'], $smallPath, 200, 200);
    
    $db->beginTransaction();
    
    // kepnev
    $nameStmt = $db->prepare("SELECT neve FROM ctermek WHERE id = :id");
    $nameStmt->execute([':id' => $ctermekid]);
    $productName = $nameStmt->fetchColumn();
    
    if (!$productName) {
        $productName = $baseName;
    }

    // UPSERT ckepek
    $checkStmt = $db->prepare("SELECT id FROM ckepek WHERE ctermekid = :ctermekid");
    $checkStmt->execute([':ctermekid' => $ctermekid]);
    
    if($checkStmt->fetch()) {
        // Létező rekord frissítése
        $sql = "UPDATE ckepek SET image_large = :large, image_small = :small, kepnev = :kepnev, format = 'jpg' WHERE ctermekid = :ctermekid";
        $stmt = $db->prepare($sql);
        $stmt->bindValue(':ctermekid', $ctermekid);
        $stmt->bindValue(':large', $largeFileName);
        $stmt->bindValue(':small', $smallFileName);
        $stmt->bindValue(':kepnev', $productName);
    } else {
        // Új bejegyzés
        $sql = "INSERT INTO ckepek (ctermekid, image_large, image_small, kepnev, format) VALUES (:ctermekid, :large, :small, :kepnev, 'jpg')";
        $stmt = $db->prepare($sql);
        $stmt->bindValue(':ctermekid', $ctermekid);
        $stmt->bindValue(':large', $largeFileName);
        $stmt->bindValue(':small', $smallFileName);
        $stmt->bindValue(':kepnev', $productName);
    }
    
    $stmt->execute();
    
    // ctermek update
    $updateStmt = $db->prepare("UPDATE ctermek SET cisImage = 1 WHERE id = :ctermekid");
    $updateStmt->execute([':ctermekid' => $ctermekid]);
    
    $db->commit();
    
    echo json_encode(['success' => true, 'message' => 'Kép sikeresen feltöltve (konvertálva JPG-re).']);

} catch (Exception $e) {
    if (isset($db) && $db->inTransaction()) {
        $db->rollBack();
    }
    $code = $e->getCode() ?: 500;
    if ($code < 100 || $code > 599) $code = 500;
    http_response_code($code);
    echo json_encode(['success' => false, 'error' => $e->getMessage()]);
}
?>
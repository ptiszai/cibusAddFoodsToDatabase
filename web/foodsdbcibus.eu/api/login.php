<?php
session_start();
header('Content-Type: application/json');
require_once '../db.php';

if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    http_response_code(405);
    echo json_encode(['success' => false, 'error' => 'Method Not Allowed']);
    exit();
}

if (empty($_POST['username']) || empty($_POST['password'])) {
    http_response_code(400);
    echo json_encode(['success' => false, 'error' => 'Felhasználónév és jelszó megadása kötelező.']);
    exit();
}

try {
    $db = DatabaseManager::getInstance()->getConnection();
    $stmt = $db->prepare("SELECT uid, uname, upwd, ufullname, ulevel FROM cusers WHERE uname = :username");
    $stmt->bindParam(':username', $_POST['username']);
    $stmt->execute();

    $user = $stmt->fetch(PDO::FETCH_ASSOC);

    if ($user && md5($_POST['password']) === $user['upwd']) {
        $_SESSION['user_id'] = $user['uid'];
        $_SESSION['username'] = $user['uname'];
        $_SESSION['fullname'] = $user['ufullname'];
        $_SESSION['user_level'] = (int)$user['ulevel'];

        echo json_encode([
            'success' => true,
            'user' => [
                'id' => $user['uid'],
                'username' => $user['uname'],
                'fullname' => $user['ufullname'],
                'level' => (int)$user['ulevel']
            ]
        ]);
    } else {
        http_response_code(401);
        echo json_encode(['success' => false, 'error' => 'Hibás felhasználónév vagy jelszó.']);
    }

} catch (Exception $e) {
    http_response_code(500);
    echo json_encode(['success' => false, 'error' => 'Adatbázis hiba: ' . $e->getMessage()]);
}
?>
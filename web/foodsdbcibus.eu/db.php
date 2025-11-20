<?php
class DatabaseManager
{

    private static $servername = "127.0.0.1";
    private static $username = "cibushungaricus_dbuser";
    private static $password = "";
    private static $dbname = "cibushungaricus_db2";

    private static $instance = null;
    private $connection;

    private function __construct()
    {
    }

    public static function getInstance()
    {
        if (self::$instance === null) {
            self::$instance = new self();
            self::$instance->connect();
        }
        return self::$instance;
    }

    private function connect()
    {
        try {
            $this->connection = new PDO(
                "mysql:host=" . self::$servername . ";dbname=" . self::$dbname . ";charset=utf8mb4",
                self::$username,
                self::$password
            );
        } catch (PDOException $e) {
            throw new Exception("Connection failed: " . $e->getMessage());
        }
    }

    public function getConnection()
    {
        return $this->connection;
    }

    public function closeConnection()
    {
        $this->connection = null;
    }
}
?>

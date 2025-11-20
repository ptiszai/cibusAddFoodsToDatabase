<!doctype html>
<html lang="hu">

<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Cibus Élelmiszer Adatbázis</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css">
    
    <link rel="icon" href="https://cibushungaricus.hu/wp-content/uploads/2020/08/logo-removebg-preview-1-e1710345005417-100x100.png" sizes="32x32">
    <link rel="apple-touch-icon" href="https://cibushungaricus.hu/wp-content/uploads/2020/08/logo-removebg-preview-1-e1710345005417.png">
    
    <style>
        body {
            background-image: url('https://cibushungaricus.hu/wp-content/uploads/2024/03/pixlr-image-generator-65f19eeb96428d886d3536e7.png');
            background-size: cover;
            background-position: center center;
            background-repeat: no-repeat;
            background-attachment: fixed;
            background-color: #f8f9fa;
        }
        .tab-content {
            background-color: white;
            border-radius: 0.375rem;
        }
        #ingredients-editor-modal.is-dimmed {
            opacity: 0.5;
            pointer-events: none;
            transition: opacity 0.15s linear;
        }
    </style>
</head>

<body>

    <div class="container-fluid mt-3">
        <header class="d-flex flex-column flex-md-row justify-content-between align-items-center mb-3">
            <div class="header-left mb-2 mb-md-0">
                <img src="https://cibushungaricus.hu/wp-content/uploads/2024/03/cropped-Cibus_logo-removebg-preview.png" alt="Cibus Hungaricus Logo" style="max-height: 60px;">
            </div>
            <div class="header-center text-center mb-2 mb-md-0">
                <h3>Cibus Élelmiszer Adatbázis</h3>
            </div>
            <div class="header-right d-flex align-items-center justify-content-center justify-content-md-end">
                 <button class="btn btn-secondary me-2" data-bs-toggle="modal" data-bs-target="#about-us-modal">Kik vagyunk?</button>
                 <div id="session-status" class="d-flex align-items-center">
                    <!-- Login/logout javascript -->
                 </div>
            </div>
        </header>
        <style>
            .header-left, .header-right { flex: 1 1 0; }
            .header-center { flex: 2 1 0; }
        </style>

        <ul class="nav nav-tabs" id="main-tabs" role="tablist">
            <li class="nav-item" role="presentation">
                <button class="nav-link active" id="products-tab" data-tab-name="products"
                    type="button">Termékek</button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link" id="manufacturers-tab" data-tab-name="manufacturers"
                    type="button">Gyártók</button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link" id="distributors-tab" data-tab-name="distributors"
                    type="button">Forgalmazók</button>
            </li>
        </ul>

        <div class="tab-content p-3 border border-top-0" id="main-content-area">
            <!-- JavaScript -->
        </div>
    </div>

    <!-- Panel meghívások -->
    <?php include 'modals/about_us_modal.php'; ?>
    <?php include 'modals/login_modal.php'; ?>
    <?php include 'modals/manufacturer_modal.php'; ?>
    <?php include 'modals/distributor_modal.php'; ?>
    <?php include 'modals/ingredients_editor_modal.php'; ?>
    <?php include 'modals/product_viewer_modal.php'; ?>
    <?php include 'modals/allergen_info_modal.php'; ?>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
    <script src="app.js"></script>

    <div style="position: fixed; bottom: 5px; left: 10px; font-size: 0.8em; color: #6c757d;">
        Version: 1.0.2
    </div>

</body>

</html>
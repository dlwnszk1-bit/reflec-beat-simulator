package com.neoncircuit.reflecm;

import android.app.Activity;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.provider.OpenableColumns;
import android.os.Bundle;
import android.os.Environment;
import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStream;

public final class ReflecMFilePicker {
    private static final int REQUEST_CODE = 4711;
    private static String targetObject;
    private static String targetMethod;

    private ReflecMFilePicker() {}

    public static void open(final Activity activity, String objectName, String methodName) {
        targetObject = objectName;
        targetMethod = methodName;
        Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT);
        intent.addCategory(Intent.CATEGORY_OPENABLE);
        intent.setType("audio/*");
        activity.startActivityForResult(intent, REQUEST_CODE);
    }

    public static boolean handleResult(Activity activity, int requestCode, int resultCode, Intent data) {
        if (requestCode != REQUEST_CODE || resultCode != Activity.RESULT_OK || data == null || data.getData() == null)
            return false;
        Uri uri = data.getData();
        try {
            String name = displayName(activity, uri);
            if (name == null || name.trim().isEmpty()) name = "ImportedSong";
            File imports = new File(activity.getExternalFilesDir(null), "imports");
            if (!imports.exists()) imports.mkdirs();
            File destination = new File(imports, safeName(name));
            InputStream input = activity.getContentResolver().openInputStream(uri);
            FileOutputStream output = new FileOutputStream(destination, false);
            byte[] buffer = new byte[8192];
            int count;
            while ((count = input.read(buffer)) >= 0) output.write(buffer, 0, count);
            input.close();
            output.close();
            if (targetObject != null && targetMethod != null)
                com.unity3d.player.UnityPlayer.UnitySendMessage(targetObject, targetMethod, destination.getAbsolutePath());
            return true;
        } catch (Exception ignored) {
            if (targetObject != null && targetMethod != null)
                com.unity3d.player.UnityPlayer.UnitySendMessage(targetObject, targetMethod, "");
            return true;
        }
    }

    private static String displayName(Activity activity, Uri uri) {
        Cursor cursor = activity.getContentResolver().query(uri, null, null, null, null);
        if (cursor == null) return null;
        try {
            int index = cursor.getColumnIndex(OpenableColumns.DISPLAY_NAME);
            if (cursor.moveToFirst() && index >= 0) return cursor.getString(index);
            return null;
        } finally { cursor.close(); }
    }

    private static String safeName(String value) {
        return value.replaceAll("[^a-zA-Z0-9._-]", "_");
    }
}

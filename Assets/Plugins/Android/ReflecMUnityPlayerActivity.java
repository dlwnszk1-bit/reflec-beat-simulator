package com.neoncircuit.reflecm;

import android.content.Intent;
import com.unity3d.player.UnityPlayerActivity;

public class ReflecMUnityPlayerActivity extends UnityPlayerActivity {
    @Override
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        ReflecMFilePicker.handleResult(this, requestCode, resultCode, data);
    }
}

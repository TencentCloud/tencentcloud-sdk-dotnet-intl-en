/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class SubtitleTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Template ID. This parameter is not required when calling CreateSubtitleTemplate.<br>This parameter is required when calling ModifySubtitleTemplate.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// <p>Template name. This parameter is required when calling CreateSubtitleTemplate. The prefix must be "subtitle", and the total name length must be 9–38 bytes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>Subtitle description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Font.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Font")]
        public string Font{ get; set; }

        /// <summary>
        /// <p>Font color.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FontColor")]
        public string FontColor{ get; set; }

        /// <summary>
        /// <p>Whether to display the background box. 0: No; 3: Yes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayBackgroundBox")]
        public long? DisplayBackgroundBox{ get; set; }

        /// <summary>
        /// <p>Horizontal distance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XPositionPercent")]
        public long? XPositionPercent{ get; set; }

        /// <summary>
        /// <p>Vertical distance.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YPositionPercent")]
        public long? YPositionPercent{ get; set; }

        /// <summary>
        /// <p>Maximum number of display lines.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxLines")]
        public long? MaxLines{ get; set; }

        /// <summary>
        /// <p>Maximum number of characters per line.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxWordsPerLine")]
        public long? MaxWordsPerLine{ get; set; }

        /// <summary>
        /// <p>Preview content.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewContent")]
        public string PreviewContent{ get; set; }

        /// <summary>
        /// <p>Preview window width.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewWindowWidth")]
        public long? PreviewWindowWidth{ get; set; }

        /// <summary>
        /// <p>Preview window height.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewWindowHeight")]
        public long? PreviewWindowHeight{ get; set; }

        /// <summary>
        /// <p>Background box color.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundBoxColor")]
        public long? BackgroundBoxColor{ get; set; }

        /// <summary>
        /// <p>Background box opacity. 0: Fully transparent; 100: Fully opaque.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundBoxAlpha")]
        public long? BackgroundBoxAlpha{ get; set; }

        /// <summary>
        /// <p>Language type of the audio/video source.<br>zh (Chinese), en (English), ja (Japanese), ko (Korean).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceLanguage")]
        public string SourceLanguage{ get; set; }

        /// <summary>
        /// <p>Target language.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetLanguage")]
        public string[] TargetLanguage{ get; set; }

        /// <summary>
        /// <p>int</p><p>Default value: 0</p><p>Mode. 0: Subtitles; 1: Subtitles + simultaneous interpretation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>Font of translated subtitles.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslateSubtitleFont")]
        public string TranslateSubtitleFont{ get; set; }

        /// <summary>
        /// <p>Color of the translated font.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslateSubtitleFontColor")]
        public long? TranslateSubtitleFontColor{ get; set; }

        /// <summary>
        /// <p>Subtitle display effect. 1: Delayed steady display; 2: Real-time dynamic display.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayMode")]
        public long? DisplayMode{ get; set; }

        /// <summary>
        /// <p>Subtitle delayed display time, in milliseconds. This parameter takes effect only when display_mode is 1.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelayTimeMS")]
        public long? DelayTimeMS{ get; set; }

        /// <summary>
        /// <p>Hot word ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HotWordsConfID")]
        public long? HotWordsConfID{ get; set; }

        /// <summary>
        /// <p>Terminology library id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TermBaseConfID")]
        public long? TermBaseConfID{ get; set; }

        /// <summary>
        /// <p>Subtitle background type. 1: Preset style; 2: Custom upload.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundType")]
        public long? BackgroundType{ get; set; }

        /// <summary>
        /// <p>Width of the text box as a percentage of the total video width. Value range: 0-100.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextBoxWidthPercent")]
        public long? TextBoxWidthPercent{ get; set; }

        /// <summary>
        /// <p>url of the background image, which is the address after the image is uploaded to cos.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroudPicURL")]
        public string BackgroudPicURL{ get; set; }

        /// <summary>
        /// <p>Distance from the background image to the leftmost side of the subtitle content as a percentage of the total video width. Value range: -10000 to 10000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundPicXPositionPercent")]
        public long? BackgroundPicXPositionPercent{ get; set; }

        /// <summary>
        /// <p>Distance from the background image to the top-left corner of the subtitle content as a percentage of the total video height. Value range: -10000 to 10000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundPicYPositionPercent")]
        public long? BackgroundPicYPositionPercent{ get; set; }

        /// <summary>
        /// <p>Width of the background image as a percentage of the total subtitle width. Value range: 0-10000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundPicWidthPercent")]
        public long? BackgroundPicWidthPercent{ get; set; }

        /// <summary>
        /// <p>Height of the background image as a percentage of the total subtitle height. Value range: 0-10000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundPicHeightPercent")]
        public long? BackgroundPicHeightPercent{ get; set; }

        /// <summary>
        /// <p>Distance from the text box to the left side as a percentage of the total video width. Value range: 0-10000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextBoxXPositionPercent")]
        public long? TextBoxXPositionPercent{ get; set; }

        /// <summary>
        /// <p>Distance from the text box to the bottom as a percentage of the total video height. Value range: 0-10000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextBoxYPositionPercent")]
        public long? TextBoxYPositionPercent{ get; set; }

        /// <summary>
        /// <p>Real-time voice translation voice id. For specific values, refer to the list of voice ids supported by Tencent Cloud TTS. 1 represents the same voice.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioTranslationVoiceType")]
        public long? AudioTranslationVoiceType{ get; set; }

        /// <summary>
        /// <p>id of the bound moderation template</p><p>Default value: 0</p><p>The default value is 0, indicating that no moderation template is bound.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditConfId")]
        public long? AuditConfId{ get; set; }

        /// <summary>
        /// <p>biztype of the bound moderation template</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioTextBizType")]
        public string AudioTextBizType{ get; set; }

        /// <summary>
        /// <p>Subtitle mode</p><p>Valid values:</p><ul><li>hardsub: embedded subtitles (hard subtitles, default)</li><li>softsub: sidecar subtitles (HLS + WebVTT)</li></ul><p>Default value: hardsub</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>Monolingual or bilingual option</p><p>Valid values:</p><ul><li>mono: monolingual subtitles</li><li>dual: bilingual subtitles</li></ul><p>Default value: mono</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleLangType")]
        public string SubtitleLangType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Font", this.Font);
            this.SetParamSimple(map, prefix + "FontColor", this.FontColor);
            this.SetParamSimple(map, prefix + "DisplayBackgroundBox", this.DisplayBackgroundBox);
            this.SetParamSimple(map, prefix + "XPositionPercent", this.XPositionPercent);
            this.SetParamSimple(map, prefix + "YPositionPercent", this.YPositionPercent);
            this.SetParamSimple(map, prefix + "MaxLines", this.MaxLines);
            this.SetParamSimple(map, prefix + "MaxWordsPerLine", this.MaxWordsPerLine);
            this.SetParamSimple(map, prefix + "PreviewContent", this.PreviewContent);
            this.SetParamSimple(map, prefix + "PreviewWindowWidth", this.PreviewWindowWidth);
            this.SetParamSimple(map, prefix + "PreviewWindowHeight", this.PreviewWindowHeight);
            this.SetParamSimple(map, prefix + "BackgroundBoxColor", this.BackgroundBoxColor);
            this.SetParamSimple(map, prefix + "BackgroundBoxAlpha", this.BackgroundBoxAlpha);
            this.SetParamSimple(map, prefix + "SourceLanguage", this.SourceLanguage);
            this.SetParamArraySimple(map, prefix + "TargetLanguage.", this.TargetLanguage);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "TranslateSubtitleFont", this.TranslateSubtitleFont);
            this.SetParamSimple(map, prefix + "TranslateSubtitleFontColor", this.TranslateSubtitleFontColor);
            this.SetParamSimple(map, prefix + "DisplayMode", this.DisplayMode);
            this.SetParamSimple(map, prefix + "DelayTimeMS", this.DelayTimeMS);
            this.SetParamSimple(map, prefix + "HotWordsConfID", this.HotWordsConfID);
            this.SetParamSimple(map, prefix + "TermBaseConfID", this.TermBaseConfID);
            this.SetParamSimple(map, prefix + "BackgroundType", this.BackgroundType);
            this.SetParamSimple(map, prefix + "TextBoxWidthPercent", this.TextBoxWidthPercent);
            this.SetParamSimple(map, prefix + "BackgroudPicURL", this.BackgroudPicURL);
            this.SetParamSimple(map, prefix + "BackgroundPicXPositionPercent", this.BackgroundPicXPositionPercent);
            this.SetParamSimple(map, prefix + "BackgroundPicYPositionPercent", this.BackgroundPicYPositionPercent);
            this.SetParamSimple(map, prefix + "BackgroundPicWidthPercent", this.BackgroundPicWidthPercent);
            this.SetParamSimple(map, prefix + "BackgroundPicHeightPercent", this.BackgroundPicHeightPercent);
            this.SetParamSimple(map, prefix + "TextBoxXPositionPercent", this.TextBoxXPositionPercent);
            this.SetParamSimple(map, prefix + "TextBoxYPositionPercent", this.TextBoxYPositionPercent);
            this.SetParamSimple(map, prefix + "AudioTranslationVoiceType", this.AudioTranslationVoiceType);
            this.SetParamSimple(map, prefix + "AuditConfId", this.AuditConfId);
            this.SetParamSimple(map, prefix + "AudioTextBizType", this.AudioTextBizType);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "SubtitleLangType", this.SubtitleLangType);
        }
    }
}


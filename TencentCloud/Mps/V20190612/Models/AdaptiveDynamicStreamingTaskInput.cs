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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class AdaptiveDynamicStreamingTaskInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Adaptive bitrate streaming template ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public ulong? Definition{ get; set; }

        /// <summary>
        /// <p>Watermark list. Up to 10 image or text watermarks are supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkSet")]
        public WatermarkInput[] WatermarkSet{ get; set; }

        /// <summary>
        /// <p>Digital watermark parameter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlindWatermark")]
        public BlindWatermarkInput BlindWatermark{ get; set; }

        /// <summary>
        /// <p>Target storage for files after adaptive bitrate streaming. If this is not specified, the upper-level OutputStorage value is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// <p>Output path for the manifest file after adaptive bitrate streaming, which can be a relative or absolute path.<br>To define the output path, the path must end with <code>.{format}</code>. For variable names, see <a href="https://www.tencentcloud.com/document/product/862/37039?from_cn_redirect=1">Filename Variables</a>.<br>Relative path example:</p><li>Filename_{variable name}.{format}</li><li>Filename.{format}</li>Absolute path example:<li>/custom path/Filename_{variable name}.{format}</li>If this is not specified, the default relative path is {inputName}_adaptiveDynamicStreaming_{definition}.{format}.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputObjectPath")]
        public string OutputObjectPath{ get; set; }

        /// <summary>
        /// <p>Output path for substream files after adaptive bitrate streaming, which can only be a relative path. If this is not specified, the default relative path is <code>{inputName}_adaptiveDynamicStreaming_{definition}_{subStreamNumber}.{format}</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubStreamObjectName")]
        public string SubStreamObjectName{ get; set; }

        /// <summary>
        /// <p>Output path for segment files after adaptive bitrate streaming (HLS only), which can only be a relative path. If this is not specified, the default relative path is <code>{inputName}_adaptiveDynamicStreaming_{definition}_{subStreamNumber}_{segmentNumber}.{format}</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentObjectName")]
        public string SegmentObjectName{ get; set; }

        /// <summary>
        /// <p>External subtitle feature. Specifies the subtitle file to be inserted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddOnSubtitles")]
        public AddOnSubtitle[] AddOnSubtitles{ get; set; }

        /// <summary>
        /// <p>Drm information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrmInfo")]
        public DrmInfo DrmInfo{ get; set; }

        /// <summary>
        /// <p>Adaptive bitrate streaming template type. Valid values:<br>Common: audio and video.<br>PureAudio: audio only.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefinitionType")]
        public string DefinitionType{ get; set; }

        /// <summary>
        /// <p>Hard subtitle (burned-in subtitle) feature. Specifies the subtitle source, font size, location, and other subtitle parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleTemplate")]
        public SubtitleTemplate SubtitleTemplate{ get; set; }

        /// <summary>
        /// <p>Extended transcoding parameter field.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StdExtInfo")]
        public string StdExtInfo{ get; set; }

        /// <summary>
        /// <p>Set the frame at the specified pts time as a key frame and segment it. Unit: milliseconds (a relative deviation of &lt;=1ms is allowed). When gop and segment duration are specified simultaneously, they will work together. Note that RawPts needs to be enabled, keep the frame rate following the source, and ensure the passed-in pts time has a corresponding frame in the source.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyPTSList")]
        public long?[] KeyPTSList{ get; set; }

        /// <summary>
        /// <p>External audio feature. Specifies the audio files to be inserted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddOnAudios")]
        public AddOnAudio[] AddOnAudios{ get; set; }

        /// <summary>
        /// <p>When not empty, directly replace the StreamInfos field of the template. The field format is the same as the StreamInfos when creating an adaptive template.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StdExtStreamInfos")]
        public AdaptiveStreamTemplate[] StdExtStreamInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamArrayObj(map, prefix + "WatermarkSet.", this.WatermarkSet);
            this.SetParamObj(map, prefix + "BlindWatermark.", this.BlindWatermark);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "OutputObjectPath", this.OutputObjectPath);
            this.SetParamSimple(map, prefix + "SubStreamObjectName", this.SubStreamObjectName);
            this.SetParamSimple(map, prefix + "SegmentObjectName", this.SegmentObjectName);
            this.SetParamArrayObj(map, prefix + "AddOnSubtitles.", this.AddOnSubtitles);
            this.SetParamObj(map, prefix + "DrmInfo.", this.DrmInfo);
            this.SetParamSimple(map, prefix + "DefinitionType", this.DefinitionType);
            this.SetParamObj(map, prefix + "SubtitleTemplate.", this.SubtitleTemplate);
            this.SetParamSimple(map, prefix + "StdExtInfo", this.StdExtInfo);
            this.SetParamArraySimple(map, prefix + "KeyPTSList.", this.KeyPTSList);
            this.SetParamArrayObj(map, prefix + "AddOnAudios.", this.AddOnAudios);
            this.SetParamArrayObj(map, prefix + "StdExtStreamInfos.", this.StdExtStreamInfos);
        }
    }
}


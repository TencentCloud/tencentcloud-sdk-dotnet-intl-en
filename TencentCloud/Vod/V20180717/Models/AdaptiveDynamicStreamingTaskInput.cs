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

namespace TencentCloud.Vod.V20180717.Models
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
        /// <p>Traceability watermark.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceWatermark")]
        public TraceWatermarkInput TraceWatermark{ get; set; }

        /// <summary>
        /// <p>Copyright watermark.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CopyRightWatermark")]
        public CopyRightWatermarkInput CopyRightWatermark{ get; set; }

        /// <summary>
        /// <p>Digital watermark.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlindWatermark")]
        public BlindWatermarkInput BlindWatermark{ get; set; }

        /// <summary>
        /// <p>External subtitle list, whose elements are subtitle IDs. Up to 16 subtitles are supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleSet")]
        public string[] SubtitleSet{ get; set; }

        /// <summary>
        /// <p>Subtitle burn-in list. Up to 2 subtitles are supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleInfoSet")]
        public SubtitleInfoInput[] SubtitleInfoSet{ get; set; }

        /// <summary>
        /// <p>Third-party DRM encryption information. Currently, initiating tasks with third-party DRM information through task flows is not supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrmInfo")]
        public ThirdPartyDrmInfo DrmInfo{ get; set; }

        /// <summary>
        /// <p>Save path of the output file. The following variable names can be used:</p><ul><li><code>{inputName}</code>: Source object file name without extension</li><li><code>{inputFormat}</code>: Source object file extension without <code>.</code></li><li><code>{format}</code>: Output file extension without <code>.</code></li><li><code>{definition}</code>: ID of the processing template used by this subtask</li><li><code>{inputFileId}</code>: FileId of the source media asset</li></ul><p>Requires OutputAsIndependentMedia=ON<br>Needs to be used with the <a href="https://www.tencentcloud.com/document/product/266/126825?from_cn_redirect=1">FileID + Path mode</a> application</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputObjectPath")]
        public string OutputObjectPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamArrayObj(map, prefix + "WatermarkSet.", this.WatermarkSet);
            this.SetParamObj(map, prefix + "TraceWatermark.", this.TraceWatermark);
            this.SetParamObj(map, prefix + "CopyRightWatermark.", this.CopyRightWatermark);
            this.SetParamObj(map, prefix + "BlindWatermark.", this.BlindWatermark);
            this.SetParamArraySimple(map, prefix + "SubtitleSet.", this.SubtitleSet);
            this.SetParamArrayObj(map, prefix + "SubtitleInfoSet.", this.SubtitleInfoSet);
            this.SetParamObj(map, prefix + "DrmInfo.", this.DrmInfo);
            this.SetParamSimple(map, prefix + "OutputObjectPath", this.OutputObjectPath);
        }
    }
}


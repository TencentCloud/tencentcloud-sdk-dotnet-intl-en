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

    public class DescribeMediaProcessUsageDataRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start date. Use the [ISO date format](https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#52).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// End date, which should be greater than or equal to the start date. Use the [ISO date format](https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#52).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <b>VOD [application](https://www.tencentcloud.com/document/product/266/14574?from_cn_redirect=1) ID. For customers who activate VOD services after December 25, 2023, when accessing resources in VOD applications (whether the default application or a newly created application), this field must be set to the app ID.</b>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// Query video processing task type. Currently supported task types include:
        /// <li> Transcoding: standard transcoding.</li>
        /// <li> Transcoding-TESHD: TSC transcoding.</li>
        /// <li> Editing: video editing</li>
        /// <li> Editing-TESHD: extremely fast high-definition video editing</li>
        /// <li> AdaptiveBitrateStreaming: adaptive bitrate streaming.</li>
        /// <li> ContentAudit: content moderation.</li>
        /// <li>ContentRecognition: content recognition.</li>
        /// <li> RemoveWatermark: remove watermark</li>
        /// <li> ExtractTraceWatermark: extract watermark</li>
        /// <li> AddTraceWatermark: Add watermark</li>
        /// <li> RebuildMedia: audio and video quality revival</li>
        /// <li> QualityInspect: audio and video quality inspection</li>
        /// <li> VideoHighlight: video intelligent highlights</li>
        /// <li> VideoTag: video intelligent tag</li>
        /// <li> VideoClassification: video intelligent classification</li>
        /// <li> VideoCover: video intelligent cover.</li>
        /// <li> VideoSegment: video intelligent splitting.</li>
        /// <li> VideoProduce: video production</li>
        /// <li> MediaCast: media forwarding.</li>
        /// <li>Transcode: Transcoding, including standard transcoding, top speed Codec, and video editing (not recommend)</li>
        /// <li>VoiceTranslation: speech translation</li>
        /// <li>JITTranscoding: JIT transcoding</li>
        /// <li>VideoSnapshot: video screenshot.</li>
        /// <li>JITEncryption: real-time encryption</li>
        /// <li>MediaEnhancement: audio and video enhancement</li>
        /// <li>ImageCompression: image compression</li>
        /// <li>ImageEnhancement: image enhancement.</li>
        /// <li>ImageSuperResolution: image super resolution.</li>
        /// <li>ImageAdvanceCompression: image advanced compression.</li>
        /// <li>ImageUnderstanding: image understanding.</li>
        /// <li>AddTraceWatermark: Add traceability watermark</li>
        /// <li>AddBlindWatermark: Add blind watermark</li>
        /// <li>AddNagraWatermark: Add NAGRA digital watermark</li>
        /// <li>ExtractTraceWatermark: extract traceability watermark.</li>
        /// <li>ExtractBlindWatermark: extract a blind watermark.</li>
        /// <li>ExtractNagraWatermark: Extract NAGRA digital watermark</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
        }
    }
}


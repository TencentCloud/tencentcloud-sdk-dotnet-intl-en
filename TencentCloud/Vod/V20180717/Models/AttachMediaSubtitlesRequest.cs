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

    public class AttachMediaSubtitlesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique identifier of a media file.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// Operation. Valid values:
        /// <li>Attach: Associate subtitles.</li>
        /// <li>Detach: remove associated subtitles.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// [Adaptive bitrate streaming template ID](https://www.tencentcloud.com/document/product/266/34071?from_cn_redirect=1#zsy).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdaptiveDynamicStreamingDefinition")]
        public ulong? AdaptiveDynamicStreamingDefinition{ get; set; }

        /// <summary>
        /// Unique identifier of the subtitle.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleIds")]
        public string[] SubtitleIds{ get; set; }

        /// <summary>
        /// Unique identifier for default subtitle. If not specified, no default subtitle is set.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultSubtitleId")]
        public string DefaultSubtitleId{ get; set; }

        /// <summary>
        /// <b>VOD [application](https://www.tencentcloud.com/document/product/266/14574?from_cn_redirect=1) ID. For customers who activate VOD from December 25, 2023, this field must be set to the app ID when accessing resources in VOD applications (whether the default application or a newly created application).</b>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamSimple(map, prefix + "AdaptiveDynamicStreamingDefinition", this.AdaptiveDynamicStreamingDefinition);
            this.SetParamArraySimple(map, prefix + "SubtitleIds.", this.SubtitleIds);
            this.SetParamSimple(map, prefix + "DefaultSubtitleId", this.DefaultSubtitleId);
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
        }
    }
}


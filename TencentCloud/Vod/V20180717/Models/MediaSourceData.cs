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

    public class MediaSourceData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Source type of the media file:
        /// <li>Record: From recording, such as live recording and live time-shift recording.</li>
        /// <li>Upload: From upload, such as pull-based upload, server-side upload, and client UGC upload.</li>
        /// <li>VideoProcessing: From video processing, such as video concatenation and video clipping.</li>
        /// <li>TrtcRecord: From TRTC companion recording.</li>
        /// <li>WebPageRecord: From panoramic recording.</li>
        /// <li>Unknown: Unknown source.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// Field passed through when the user creates the file.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceContext")]
        public string SourceContext{ get; set; }

        /// <summary>
        /// Live recording information. This parameter is valid only when the file source is Record.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveRecordInfo")]
        public LiveRecordInfo LiveRecordInfo{ get; set; }

        /// <summary>
        /// TRTC companion recording information. This parameter is valid only when the file source is TrtcRecord.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrtcRecordInfo")]
        public TrtcRecordInfo TrtcRecordInfo{ get; set; }

        /// <summary>
        /// Panoramic recording information. This parameter is valid only when the file source is WebPageRecord.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebPageRecordInfo")]
        public WebPageRecordInfo WebPageRecordInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "SourceContext", this.SourceContext);
            this.SetParamObj(map, prefix + "LiveRecordInfo.", this.LiveRecordInfo);
            this.SetParamObj(map, prefix + "TrtcRecordInfo.", this.TrtcRecordInfo);
            this.SetParamObj(map, prefix + "WebPageRecordInfo.", this.WebPageRecordInfo);
        }
    }
}


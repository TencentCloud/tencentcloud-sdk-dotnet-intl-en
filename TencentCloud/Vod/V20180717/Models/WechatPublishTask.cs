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

    public class WechatPublishTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// Task status. Valid values:
        /// WAITING: waiting.
        /// PROCESSING: Processing;
        /// FINISH: completed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Error code.
        /// <li>0: success;</li>
        /// <li>Other value: failure.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrCode")]
        public long? ErrCode{ get; set; }

        /// <summary>
        /// Error message.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// Video file ID to publish.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// Template ID for publishing on WeChat.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public ulong? Definition{ get; set; }

        /// <summary>
        /// Transcoding template ID of the published video. 0 represents the original video.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceDefinition")]
        public ulong? SourceDefinition{ get; set; }

        /// <summary>
        /// WeChat publishing status. Valid values:
        /// <li>FAIL: Failed;</li>
        /// <li>SUCCESS: Succeeded;</li>
        /// <li>AUDITNOTPASS: failed to pass moderation;</li>
        /// <li>NOTTRIGGERED: Publishing on WeChat has not been initiated.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatStatus")]
        public string WechatStatus{ get; set; }

        /// <summary>
        /// WeChat Vid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatVid")]
        public string WechatVid{ get; set; }

        /// <summary>
        /// WeChat address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatUrl")]
        public string WechatUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ErrCode", this.ErrCode);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "SourceDefinition", this.SourceDefinition);
            this.SetParamSimple(map, prefix + "WechatStatus", this.WechatStatus);
            this.SetParamSimple(map, prefix + "WechatVid", this.WechatVid);
            this.SetParamSimple(map, prefix + "WechatUrl", this.WechatUrl);
        }
    }
}


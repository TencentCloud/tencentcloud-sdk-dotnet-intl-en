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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ImageAutoAuthorizedTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public long? TaskId{ get; set; }

        /// <summary>
        /// Licensing method. Valid values: `AUTO` (automatic licensing); `MANUAL` (manual licensing).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Task date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizedDate")]
        public string AuthorizedDate{ get; set; }

        /// <summary>
        /// Image source. Valid values: `LOCAL` (local image); `REGISTRY` (repository image).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// Last licensing time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastAuthorizedTime")]
        public string LastAuthorizedTime{ get; set; }

        /// <summary>
        /// Number of images automatically licensed successfully
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessCount")]
        public long? SuccessCount{ get; set; }

        /// <summary>
        /// Number of images failed to be automatically licensed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailCount")]
        public long? FailCount{ get; set; }

        /// <summary>
        /// Error code for the last task. Valid values: `REACH_LIMIT` (reaching the upper limit on licenses); `LICENSE_INSUFFICIENT` (insufficient licenses).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestFailCode")]
        public string LatestFailCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "AuthorizedDate", this.AuthorizedDate);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "LastAuthorizedTime", this.LastAuthorizedTime);
            this.SetParamSimple(map, prefix + "SuccessCount", this.SuccessCount);
            this.SetParamSimple(map, prefix + "FailCount", this.FailCount);
            this.SetParamSimple(map, prefix + "LatestFailCode", this.LatestFailCode);
        }
    }
}


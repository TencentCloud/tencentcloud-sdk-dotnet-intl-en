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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class DescribeStaffStatusHistoryRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// App ID (required). can be used to view https://console.cloud.tencent.com/ccc.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public long? SdkAppId{ get; set; }

        /// <summary>
        /// Agent account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaffUserId")]
        public string StaffUserId{ get; set; }

        /// <summary>
        /// Start timestamp. Unix second-level timestamp. supports up to nearly 180 days.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTimestamp")]
        public long? StartTimestamp{ get; set; }

        /// <summary>
        /// End timestamp, Unix second-level timestamp. the interval range between end time and start time is less than 7 days.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimestamp")]
        public long? EndTimestamp{ get; set; }

        /// <summary>
        /// Specifies the cursor used during paginated retrieval.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cursor")]
        public string Cursor{ get; set; }

        /// <summary>
        /// Specifies the pagination size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "StaffUserId", this.StaffUserId);
            this.SetParamSimple(map, prefix + "StartTimestamp", this.StartTimestamp);
            this.SetParamSimple(map, prefix + "EndTimestamp", this.EndTimestamp);
            this.SetParamSimple(map, prefix + "Cursor", this.Cursor);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
        }
    }
}


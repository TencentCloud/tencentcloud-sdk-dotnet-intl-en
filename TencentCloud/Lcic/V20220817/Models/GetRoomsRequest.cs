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

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class GetRoomsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The SDKAppID assigned by LCIC.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// The start time. The default start time is 30 minutes before the current time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// The end time. The default end time is 30 minutes after the current time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// The page to return records from. Pagination starts from 1.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public ulong? Page{ get; set; }

        /// <summary>
        /// The number of records per page. The default is 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Classroom status. Default display all classes, 0 is not started, 1 is in class, 2 is finished, 3 is expired
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong?[] Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Page", this.Page);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
        }
    }
}


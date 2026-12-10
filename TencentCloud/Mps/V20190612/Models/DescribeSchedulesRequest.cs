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

    public class DescribeSchedulesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The IDs of the schemes to query. Array length limit: 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleIds")]
        public long?[] ScheduleIds{ get; set; }

        /// <summary>
        /// The trigger type. Valid values:
        /// <li>`CosFileUpload`: The scheme is triggered when a file is uploaded to Tencent Cloud Object Storage (COS).</li>
        /// <li>`AwsS3FileUpload`: The scheme is triggered when a file is uploaded to AWS S3.</li>
        /// If you do not specify this parameter or leave it empty, all schemes will be returned regardless of the trigger type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerType")]
        public string TriggerType{ get; set; }

        /// <summary>
        /// The scheme status. Valid values:
        /// <li>`Enabled`</li>
        /// <li>`Disabled`</li>
        /// If you do not specify this parameter, all schemes will be returned regardless of the status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// The pagination offset. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// The maximum number of records to return. Default value: 10. Maximum value: 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ScheduleIds.", this.ScheduleIds);
            this.SetParamSimple(map, prefix + "TriggerType", this.TriggerType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}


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

namespace TencentCloud.Dbbrain.V20191016.Models
{
    using System.Collections.Generic;

    public class CreateSchedulerMailProfileRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Value range: 1-7, representing Monday to Sunday respectively.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeekConfiguration")]
        public long?[] WeekConfiguration{ get; set; }

        /// <summary>
        /// Email configurations
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProfileInfo")]
        public ProfileInfo ProfileInfo{ get; set; }

        /// <summary>
        /// Configuration name, which needs to be unique. For scheduled task reports, the name should be in the format of "scheduler_" + {instanceId}, such as "schduler_cdb-test".
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProfileName")]
        public string ProfileName{ get; set; }

        /// <summary>
        /// Configure the instance ID that you need to generate the health report.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindInstanceId")]
        public string BindInstanceId{ get; set; }

        /// <summary>
        /// Service type. Valid values: `mysql` (TencentDB for MySQL), `cynosdb` (TDSQL-C for MySQL). Default value: `mysql`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "WeekConfiguration.", this.WeekConfiguration);
            this.SetParamObj(map, prefix + "ProfileInfo.", this.ProfileInfo);
            this.SetParamSimple(map, prefix + "ProfileName", this.ProfileName);
            this.SetParamSimple(map, prefix + "BindInstanceId", this.BindInstanceId);
            this.SetParamSimple(map, prefix + "Product", this.Product);
        }
    }
}


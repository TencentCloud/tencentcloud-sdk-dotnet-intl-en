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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class CosDetailSets : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Bucket name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// The start time of the usage
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DosageBeginTime")]
        public string DosageBeginTime{ get; set; }

        /// <summary>
        /// The end time of the usage
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DosageEndTime")]
        public string DosageEndTime{ get; set; }

        /// <summary>
        /// Subproduct name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubProductCodeName")]
        public string SubProductCodeName{ get; set; }

        /// <summary>
        /// Billable item name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingItemCodeName")]
        public string BillingItemCodeName{ get; set; }

        /// <summary>
        /// Usage
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DosageValue")]
        public string DosageValue{ get; set; }

        /// <summary>
        /// Unit of the billable item
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamSimple(map, prefix + "DosageBeginTime", this.DosageBeginTime);
            this.SetParamSimple(map, prefix + "DosageEndTime", this.DosageEndTime);
            this.SetParamSimple(map, prefix + "SubProductCodeName", this.SubProductCodeName);
            this.SetParamSimple(map, prefix + "BillingItemCodeName", this.BillingItemCodeName);
            this.SetParamSimple(map, prefix + "DosageValue", this.DosageValue);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
        }
    }
}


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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class Partitioning : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Conversion policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Strategy")]
        public string Strategy{ get; set; }

        /// <summary>
        /// Bucket policy parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumBuckets")]
        public long? NumBuckets{ get; set; }

        /// <summary>
        /// Field name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldNames")]
        public string[] FieldNames{ get; set; }

        /// <summary>
        /// Policy parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// Field name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldName")]
        public string[] FieldName{ get; set; }

        /// <summary>
        /// Yearly partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YearPartitioning")]
        public SingleFieldPartitioning YearPartitioning{ get; set; }

        /// <summary>
        /// Monthly partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonthPartitioning")]
        public SingleFieldPartitioning MonthPartitioning{ get; set; }

        /// <summary>
        /// Daily partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayPartitioning")]
        public SingleFieldPartitioning DayPartitioning{ get; set; }

        /// <summary>
        /// Hourly partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HourPartitioning")]
        public SingleFieldPartitioning HourPartitioning{ get; set; }

        /// <summary>
        /// Field-based partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdentityPartitioning")]
        public SingleFieldPartitioning IdentityPartitioning{ get; set; }

        /// <summary>
        /// List partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListPartitioning")]
        public ListPartitioning ListPartitioning{ get; set; }

        /// <summary>
        /// Range partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RangePartitioning")]
        public RangePartitioning RangePartitioning{ get; set; }

        /// <summary>
        /// Bucket partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketPartitioning")]
        public BucketPartitioning BucketPartitioning{ get; set; }

        /// <summary>
        /// Truncated partitioning policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TruncatePartitioning")]
        public TruncatePartitioning TruncatePartitioning{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Strategy", this.Strategy);
            this.SetParamSimple(map, prefix + "NumBuckets", this.NumBuckets);
            this.SetParamArraySimple(map, prefix + "FieldNames.", this.FieldNames);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamArraySimple(map, prefix + "FieldName.", this.FieldName);
            this.SetParamObj(map, prefix + "YearPartitioning.", this.YearPartitioning);
            this.SetParamObj(map, prefix + "MonthPartitioning.", this.MonthPartitioning);
            this.SetParamObj(map, prefix + "DayPartitioning.", this.DayPartitioning);
            this.SetParamObj(map, prefix + "HourPartitioning.", this.HourPartitioning);
            this.SetParamObj(map, prefix + "IdentityPartitioning.", this.IdentityPartitioning);
            this.SetParamObj(map, prefix + "ListPartitioning.", this.ListPartitioning);
            this.SetParamObj(map, prefix + "RangePartitioning.", this.RangePartitioning);
            this.SetParamObj(map, prefix + "BucketPartitioning.", this.BucketPartitioning);
            this.SetParamObj(map, prefix + "TruncatePartitioning.", this.TruncatePartitioning);
        }
    }
}


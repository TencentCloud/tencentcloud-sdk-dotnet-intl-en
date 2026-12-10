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

namespace TencentCloud.Intlpartnersmgt.V20220928.Models
{
    using System.Collections.Generic;

    public class DescribeCustomerBillDownloadUrlRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The month to which the bill belongs, formatted as yyyy-mm; the earliest month available for query is june, 2022. current month's billing data may be inaccurate; please download the current month's bill after it is generated at 1:00 on the 5th of the next month.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Month")]
        public string Month{ get; set; }

        /// <summary>
        /// Bill type. valid values: [billResource, billDetail, billResourcePack, billDetailPack]. `billResource`: resource bill; `billDetail`: detailed bill; `billResourcePack`: resource bill package; `billDetailPack`: detailed bill package.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileType")]
        public string FileType{ get; set; }

        /// <summary>
        /// Customer type. valid values: [Customer, Reseller, ResellerCustomer]. `Customer`: direct customer; `Reseller`: secondary reseller; `ResellerCustomer`: reseller's customers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerUinType")]
        public string CustomerUinType{ get; set; }

        /// <summary>
        /// Language. valid values: [zh_cn, en]. default is `en` (english).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileLanguage")]
        public string FileLanguage{ get; set; }

        /// <summary>
        /// Customer uin. when downloading the bill package (FileType is billResourcePack or billDetailPack), CustomerUin is not passed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerUin")]
        public long? CustomerUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Month", this.Month);
            this.SetParamSimple(map, prefix + "FileType", this.FileType);
            this.SetParamSimple(map, prefix + "CustomerUinType", this.CustomerUinType);
            this.SetParamSimple(map, prefix + "FileLanguage", this.FileLanguage);
            this.SetParamSimple(map, prefix + "CustomerUin", this.CustomerUin);
        }
    }
}

